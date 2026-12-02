// Reputation Tracker (Caves of Qud mod)
// Logs every change to the player's faction reputation and writes it to a local
// page (~/QudRepTracker/rep.html on Mac and Linux, Documents\QudRepTracker on Windows).
//
// The history lives inside the save game, so reloading a Roleplay checkpoint
// rewinds it along with everything else.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using XRL;
using XRL.Messages;
using XRL.World;

namespace QudRepTracker
{
    /// <summary>
    /// Game system that owns the reputation history. Its public fields are saved
    /// with the game (IScribedSystem saves public instance fields by name).
    /// </summary>
    [Serializable]
    [HasGameBasedStaticCache]
    public class RepTrackerSystem : IScribedSystem
    {
        // ---- Saved with the game -------------------------------------------
        /// <summary>One line per faction: name TAB starting reputation.</summary>
        public string Baseline = "";
        /// <summary>One line per change: turn TAB faction TAB from TAB to TAB type TAB cause.</summary>
        public string Log = "";
        /// <summary>Turn the tracker started recording (-1 until the first baseline).</summary>
        public long StartTurn = -1;

        // ---- Not saved (private fields are skipped) ------------------------
        private Dictionary<string, int> known;          // last value we recorded per faction
        private Dictionary<string, string[]> pending;   // cause text waiting for the matching change event
        private long lastReconcileTurn = -1;
        private long lastWriteTurn = -1000;
        private bool dirty;
        private static bool announced;                   // "open rep.html" message: once per game launch
        [GameBasedStaticCache] private static bool reportedError;   // reset to false on every new game and load

        const int ReconcileEveryTurns = 10;
        const int RefreshEveryTurns = 100;

        public override void Register(XRLGame Game, IEventRegistrar Registrar)
        {
            Registrar.Register(EventID: AfterReputationChangeEvent.ID, Order: 0, Serialize: false);
            Registrar.Register(EventID: AfterPlayerBodyChangeEvent.ID, Order: 0, Serialize: false);
            Registrar.Register(EventID: EndTurnEvent.ID, Order: 0, Serialize: false);
            base.Register(Game, Registrar);
        }

        /// <summary>Fired by the game after every Reputation.Modify call.</summary>
        public override bool HandleEvent(AfterReputationChangeEvent E)
        {
            try
            {
                if (E.Faction != null && !E.Transient && E.From != E.To)
                {
                    EnsureStarted();
                    string name = E.Faction.Name;
                    string[] cause = TakeCause(name);
                    string type = !string.IsNullOrEmpty(E.Type) ? E.Type : (cause != null ? cause[0] : "");
                    string because = cause != null ? cause[1] : "";
                    Append(The.Game.Turns, name, E.From, E.To, type, because);
                    WriteData();
                }
            }
            catch (Exception ex) { ReportError(ex); }
            return base.HandleEvent(E);
        }

        /// <summary>The player took over another body (domination etc.): move the listener with them.</summary>
        public override bool HandleEvent(AfterPlayerBodyChangeEvent E)
        {
            EnsureListener();
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(EndTurnEvent E)
        {
            try
            {
                long turn = The.Game.Turns;
                EnsureStarted();
                if (!announced) OnGameReady();
                if (turn - lastReconcileTurn >= ReconcileEveryTurns)
                {
                    lastReconcileTurn = turn;
                    Reconcile();
                }
                if (dirty || turn - lastWriteTurn >= RefreshEveryTurns) WriteData();
            }
            catch (Exception ex) { ReportError(ex); }
            return base.HandleEvent(E);
        }

        /// <summary>Called after a save is loaded (including a checkpoint reload).</summary>
        public void OnGameLoaded()
        {
            known = null;
            pending = null;
            lastReconcileTurn = -1;
            EnsureStarted();
            Reconcile();
            OnGameReady();
        }

        void OnGameReady()
        {
            EnsureListener();
            WritePage();
            WriteData();
            if (!announced)
            {
                announced = true;
                string page = Path.Combine(OutputDir, "rep.html").Replace("&", "&&").Replace("^", "^^");
                MessageQueue.AddPlayerMessage("{{C|Reputation Tracker}}: open " + page + " in a browser.", Color: null, Capitalize: false);
            }
        }

        /// <summary>Stored by the listener part just before the matching AfterReputationChangeEvent.</summary>
        public void SetCause(string faction, string type, string because)
        {
            if (string.IsNullOrEmpty(faction)) return;
            if (pending == null) pending = new Dictionary<string, string[]>();
            pending[faction] = new[] { Clean(type), Clean(because) };
        }

        string[] TakeCause(string faction)
        {
            if (pending == null || faction == null) return null;
            string[] c;
            if (pending.TryGetValue(faction, out c)) { pending.Remove(faction); return c; }
            return null;
        }

        // ---- History --------------------------------------------------------

        void EnsureStarted()
        {
            if (StartTurn >= 0) return;
            var sb = new StringBuilder();
            foreach (Faction f in Factions.Loop())
            {
                if (f == null || string.IsNullOrEmpty(f.Name)) continue;
                sb.Append(Clean(f.Name)).Append('\t').Append(Rep(f).ToString(CultureInfo.InvariantCulture)).Append('\n');
            }
            Baseline = sb.ToString();
            StartTurn = The.Game.Turns;
            known = null;
            dirty = true;
        }

        void Append(long turn, string faction, int from, int to, string type, string because)
        {
            Known();
            Log += turn.ToString(CultureInfo.InvariantCulture) + "\t" + Clean(faction) + "\t" + from.ToString(CultureInfo.InvariantCulture) + "\t"
                 + to.ToString(CultureInfo.InvariantCulture) + "\t" + Clean(type) + "\t" + Clean(because) + "\n";
            known[faction] = to;
            dirty = true;
        }

        /// <summary>
        /// Catches changes that bypass Reputation.Modify (for example Reputation.Set),
        /// and factions that appear mid-game. These are logged without a cause.
        /// </summary>
        void Reconcile()
        {
            var k = Known();
            foreach (Faction f in Factions.Loop())
            {
                if (f == null || string.IsNullOrEmpty(f.Name)) continue;
                int now = Rep(f);
                int was;
                if (!k.TryGetValue(f.Name, out was))
                {
                    Baseline += Clean(f.Name) + "\t" + now.ToString(CultureInfo.InvariantCulture) + "\n";
                    k[f.Name] = now;
                    dirty = true;
                }
                else if (was != now)
                {
                    Append(The.Game.Turns, f.Name, was, now, "", "");
                }
            }
        }

        Dictionary<string, int> Known()
        {
            if (known != null) return known;
            known = new Dictionary<string, int>();
            foreach (var line in Lines(Baseline))
            {
                var p = line.Split('\t');
                int v;
                if (p.Length >= 2 && int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) known[p[0]] = v;
            }
            foreach (var line in Lines(Log))
            {
                var p = line.Split('\t');
                int v;
                if (p.Length >= 4 && int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) known[p[1]] = v;
            }
            return known;
        }

        static int Rep(Faction f) { return The.Game.PlayerReputation.Get(f); }

        // ---- Output -----------------------------------------------------------

        public static string OutputDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "QudRepTracker"); }
        }

        void EnsureListener()
        {
            var player = The.Player;
            if (player != null) player.RequirePart<RepTrackerListener>(Creation: false);   // adds it only if missing
        }

        void WritePage()
        {
            try
            {
                Directory.CreateDirectory(OutputDir);
                string path = Path.Combine(OutputDir, "rep.html");
                if (!File.Exists(path) || File.ReadAllText(path) != RepTrackerPage.Html) WriteAtomic(path, RepTrackerPage.Html);
            }
            catch (Exception ex) { ReportError(ex); }
        }

        void WriteData()
        {
            try
            {
                Directory.CreateDirectory(OutputDir);
                WriteAtomic(Path.Combine(OutputDir, "rep_data.js"), BuildData());
                lastWriteTurn = The.Game.Turns;
                dirty = false;
            }
            catch (Exception ex) { ReportError(ex); }
        }

        string BuildData()
        {
            var starts = new Dictionary<string, int>();
            foreach (var line in Lines(Baseline))
            {
                var p = line.Split('\t');
                int v;
                if (p.Length >= 2 && int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out v) && !starts.ContainsKey(p[0])) starts[p[0]] = v;
            }
            var changed = new HashSet<string>();
            var ev = new StringBuilder();
            foreach (var line in Lines(Log))
            {
                var p = line.Split('\t');
                if (p.Length < 4) continue;
                changed.Add(p[1]);
                if (ev.Length > 0) ev.Append(',');
                ev.Append("{\"turn\":").Append(p[0]).Append(",\"faction\":").Append(Js(p[1]))
                  .Append(",\"from\":").Append(p[2]).Append(",\"to\":").Append(p[3])
                  .Append(",\"type\":").Append(Js(p.Length > 4 ? p[4] : ""))
                  .Append(",\"cause\":").Append(Js(p.Length > 5 ? p[5] : "")).Append('}');
            }
            var fs = new StringBuilder();
            foreach (Faction f in Factions.Loop())
            {
                if (f == null || string.IsNullOrEmpty(f.Name)) continue;
                if (!f.Visible && !changed.Contains(f.Name)) continue;
                int now = Rep(f);
                int start;
                if (!starts.TryGetValue(f.Name, out start)) start = now;
                if (fs.Length > 0) fs.Append(',');
                fs.Append("{\"id\":").Append(Js(f.Name)).Append(",\"name\":").Append(Js(Clean(f.DisplayName ?? f.Name)))
                  .Append(",\"start\":").Append(start).Append(",\"now\":").Append(now)
                  .Append(",\"visible\":").Append(f.Visible ? "true" : "false").Append('}');
            }
            string location = "";
            try { var z = The.Player != null ? The.Player.CurrentZone : null; if (z != null) location = Clean(z.DisplayName); } catch { }

            long written = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
            var sb = new StringBuilder();
            sb.Append("window.REP_DATA = {\"written\":").Append(written)
              .Append(",\"gameId\":").Append(Js(The.Game.GameID))
              .Append(",\"player\":").Append(Js(Clean(The.Game.PlayerName)))
              .Append(",\"location\":").Append(Js(location))
              .Append(",\"turn\":").Append(The.Game.Turns)
              .Append(",\"startTurn\":").Append(StartTurn)
              .Append(",\"factions\":[").Append(fs).Append(']')
              .Append(",\"events\":[").Append(ev).Append("]};\n");
            return sb.ToString();
        }

        static void WriteAtomic(string path, string text)
        {
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, text, new UTF8Encoding(false));
            // Swap the new file in whole, so the page never reads half of one. If the swap fails (on Windows,
            // antivirus or OneDrive can hold the old file for a moment), copy over it instead. Same approach as Qud HUD.
            try
            {
                if (File.Exists(path)) File.Replace(tmp, path, null);
                else File.Move(tmp, path);
            }
            catch (Exception)
            {
                File.Copy(tmp, path, true);
                File.Delete(tmp);
            }
        }

        /// <summary>
        /// Every error goes to Player.log with full details (wiki: Modding:Scripting, Debugging).
        /// The player sees one line in the message log per game, so errors can't flood it.
        /// </summary>
        public static void ReportError(Exception ex)
        {
            UnityEngine.Debug.LogError("[Reputation Tracker] " + ex);
            if (reportedError) return;
            reportedError = true;
            MessageQueue.AddPlayerMessage("Reputation Tracker hit an error and may stop updating (details in Player.log): " + ex.Message, Color: "R", Capitalize: false);
        }

        // ---- Text helpers -----------------------------------------------------

        static readonly Regex Markup = new Regex(@"\{\{[^|}]*\||\}\}|&[A-Za-z]|\^[A-Za-z]");

        /// <summary>Strips Qud color markup and anything that would break the tab-separated log.</summary>
        static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = Markup.Replace(s, "");
            return s.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();
        }

        static IEnumerable<string> Lines(string s)
        {
            if (string.IsNullOrEmpty(s)) yield break;
            foreach (var line in s.Split('\n')) if (line.Length > 0) yield return line;
        }

        static string Js(string s)
        {
            if (s == null) return "\"\"";
            var sb = new StringBuilder("\"");
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '<': sb.Append("\\u003c"); break;
                    case '>': sb.Append("\\u003e"); break;
                    case '&': sb.Append("\\u0026"); break;
                    default:
                        if (c < 0x20 || c == (char)0x2028 || c == (char)0x2029) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.Append('"').ToString();
        }
    }

    /// <summary>
    /// Sits on the player to catch the game's older "ReputationChanged" event, which is the
    /// only one that carries the cause text. It fires just before AfterReputationChangeEvent.
    /// </summary>
    [Serializable]
    public class RepTrackerListener : IScribedPart
    {
        public override void Register(GameObject Object, IEventRegistrar Registrar)
        {
            Registrar.Register("ReputationChanged");
            base.Register(Object, Registrar);
        }

        public override bool FireEvent(Event E)
        {
            if (E.ID == "ReputationChanged")
            {
                try
                {
                    object fo = E.GetParameter("Faction");
                    string name = fo is Faction ? ((Faction)fo).Name : fo as string;
                    object type = E.GetParameter("Type");
                    object because = E.GetParameter("Because");
                    var sys = The.Game != null ? The.Game.GetSystem<RepTrackerSystem>() : null;
                    if (sys != null && name != null) sys.SetCause(name, type != null ? type.ToString() : "", because != null ? because.ToString() : "");
                }
                catch (Exception ex) { RepTrackerSystem.ReportError(ex); }
            }
            return base.FireEvent(E);
        }
    }

    /// <summary>New game: add the system and the listener.</summary>
    [PlayerMutator]
    public class RepTrackerNewGame : IPlayerMutator
    {
        public void mutate(GameObject player)
        {
            The.Game.RequireSystem<RepTrackerSystem>();
            player.RequirePart<RepTrackerListener>(Creation: false);
        }
    }

    /// <summary>Loaded save (including saves from before the mod was installed, and checkpoint reloads).</summary>
    [HasCallAfterGameLoaded]
    public static class RepTrackerLoaded
    {
        [CallAfterGameLoaded]
        public static void AfterGameLoaded()
        {
            if (The.Game == null) return;
            The.Game.RequireSystem<RepTrackerSystem>().OnGameLoaded();
        }
    }
}
