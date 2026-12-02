// Generated from page/index.html by make_page_cs.py. Edit the HTML, not this file.
namespace QudRepTracker
{
    public static class RepTrackerPage
    {
        public const string Html = @"<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1"">
<title>Reputation Tracker</title>
<style>
  /* VOICE: a second-monitor readout that sits beside Qud HUD.
     IDEA: the game's own panel chrome, bracketed titles on doubled rules.
     PICTURE: stepped reputation lines over the game's five attitude bands.
     COLOUR and TYPE: Qud HUD's teal-black, sand-yellow titles, monospace throughout.
     LAYOUT: chart full width, Standing and Recent changes side by side above 750px, status footer. */
  :root{
    color-scheme:dark;
    --bg:#0d1b1e; --line:#2b4a50; --text:#cfd8d6; --dim:#7d9a9a; --faint:#4d6a6e;
    --title:#e6cf6e; --accent:#6fc3d4; --good:#7ccf5a; --bad:#e0623d; --amber:#e0a03d;
  }
  *{box-sizing:border-box;min-width:0}
  html,body{margin:0;background:var(--bg);color:var(--text)}
  body{font:13.5px/1.45 ui-monospace,""SF Mono"",Menlo,Consolas,""Liberation Mono"",monospace;overflow-x:clip}
  .wrap{max-width:1280px;margin:0 auto;padding:18px 20px 72px}

  header{display:flex;justify-content:space-between;align-items:flex-end;gap:14px;flex-wrap:wrap;margin-bottom:18px}
  h1{margin:0 0 4px;font-size:30px;font-weight:500;color:var(--title)}
  .where{text-align:right;color:var(--dim)}
  .where b{display:block;color:var(--text);font-weight:500;font-size:18px}

  .panel{position:relative;border:1px solid var(--line);outline:1px solid var(--line);outline-offset:3px;
         padding:22px 18px 16px;margin:16px 4px 26px}
  .ptitle{position:absolute;top:-11px;left:12px;background:var(--bg);padding:0 7px;color:var(--title);font-size:15px;white-space:nowrap}
  .ptitle .br{color:var(--accent)}
  .pctl{position:absolute;top:-11px;right:12px;background:var(--bg);padding:0 7px;color:var(--dim);font-size:12px;display:flex;gap:6px;align-items:center}
  .pctl button, .ctl button{font:inherit;color:var(--dim);background:none;border:1px solid var(--line);padding:1px 7px;cursor:pointer}
  .pctl button[aria-pressed=""true""], .ctl button[aria-pressed=""true""]{color:var(--bg);background:var(--accent);border-color:var(--accent)}
  .pctl button:focus-visible, .ctl button:focus-visible{outline:2px solid var(--title);outline-offset:2px}
  /* Control rows inside a panel: chart footer (help, reset) and the Standing filter. */
  .ctl{display:flex;flex-wrap:wrap;gap:6px;align-items:center;color:var(--dim);font-size:12px}
  .ctl .sp{flex:1}
  .ctl button.lnk{border-color:transparent;padding:1px 0;text-decoration:underline dotted;text-underline-offset:3px}
  .ctl button.lnk[aria-expanded=""true""]{color:var(--text)}
  .ctl button:disabled{opacity:.4;cursor:default}
  .ctl button:not(:disabled):hover{color:var(--text)}
  .ctl button[aria-pressed=""true""]:hover{color:var(--bg)}

  #chart{position:relative}
  #chart svg{display:block;width:100%;overflow:visible}
  .ln{fill:none;stroke-linejoin:round;transition:opacity .12s}
  .lab{transition:opacity .12s}
  svg.dim .ln, svg.dim .lab{opacity:.2}
  svg.dim .ln.hov, svg.dim .lab.hov{opacity:1}
  svg.dim .ln.gray.hov{stroke:#e8efed;stroke-width:2.5}
  svg.dim .lab.hov text{font-weight:700}
  .hit{fill:none;stroke:transparent;stroke-width:12;cursor:pointer}
  .tip{position:absolute;pointer-events:none;background:#081315;border:1px solid var(--line);padding:7px 9px;
       font-size:12px;line-height:1.5;min-width:200px;max-width:310px;display:none;z-index:2}
  .tip .h{color:var(--title);margin-bottom:4px}
  .tip .c{color:var(--dim)}
  .empty{color:var(--dim);padding:36px 0;text-align:center}

  .cols{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:0 24px}
  @media (max-width:750px){.cols{grid-template-columns:1fr}}

  table{width:100%;border-collapse:collapse}
  th{font-weight:400;color:var(--dim);text-align:left;font-size:12px;padding:0 5px 7px}
  td{padding:4px 5px;border-top:1px solid #16292c;vertical-align:baseline}
  td.n, th.n{text-align:right;font-variant-numeric:tabular-nums;white-space:nowrap}
  tr.row.on{cursor:pointer}
  tr.row.on:hover td, tr.row.hov td{background:#132629}
  tr.row:focus-visible{outline:2px solid var(--title)}
  td.fn{padding-left:21px}
  td.fn .sw{margin-left:-16px}
  .sw{display:inline-block;width:9px;height:9px;margin-right:7px;border:1px solid var(--faint);vertical-align:0}
  .up{color:var(--good)} .down{color:var(--bad)}
  .band{color:var(--dim);font-size:12px}
  .quiet{color:var(--faint)}

  /* Recent changes fills its panel, which side by side matches Standing's height, and scrolls inside it.
     height:0 + flex-grow keeps a long log from stretching the row; min-height keeps it usable when Standing is short. */
  .logpanel{display:flex;flex-direction:column}
  .log{list-style:none;margin:0;padding:0;overflow:auto;flex:1 1 auto;height:0;min-height:300px}
  @media (max-width:750px){.log{height:auto;max-height:400px}}
  .log li{padding:4px 0;border-top:1px solid #16292c}
  .log li:first-child{border-top:0}
  .log .t{color:var(--dim);font-size:12px}

  .hint{color:var(--dim);font-size:12px;margin:6px 0 0;max-width:80ch}

  .notice{border:1px solid var(--amber);padding:12px 16px;margin:0 4px 22px;max-width:90ch}
  .notice h2{margin:0 0 6px;font-size:15px;font-weight:500;color:var(--amber)}
  .notice p{margin:6px 0}
  .notice pre{background:#081215;border:1px solid var(--line);padding:6px 9px;overflow-x:auto;margin:8px 0}
  .credit{color:var(--faint);font-size:12px;margin:0 4px}
  .credit a{color:var(--dim)}
  footer{position:fixed;left:0;right:0;bottom:0;background:var(--bg);border-top:1px solid var(--line);
         padding:7px 20px;color:var(--dim);font-size:12px;display:flex;gap:10px;align-items:center}
  .dot{width:8px;height:8px;border-radius:50%;background:var(--amber);flex:none}
  .dot.ok{background:var(--good)} .dot.bad{background:var(--bad)}
</style>
</head>
<body>
<div class=""wrap"">
  <header>
    <div>
      <h1 id=""pname"">Reputation</h1>
      <div>Reputation over time</div>
    </div>
    <div class=""where""><b id=""ploc""></b><span id=""pturn""></span></div>
  </header>

  <!-- Linux Flatpak browsers get only this file, not its folder, so rep_data.js never loads. Shown only then. -->
  <section class=""notice"" id=""sandboxed"" role=""alert"" hidden>
    <h2>This browser can't see the game's data</h2>
    <p>It's a Flatpak app (for example, the Firefox that ships with Bazzite), so it was given only this page and not the folder it's in. Run this once in a terminal, then restart the browser:</p>
    <pre>flatpak override --user --filesystem=~/QudRepTracker:ro org.mozilla.firefox</pre>
    <p>For another browser, replace <code>org.mozilla.firefox</code> with its ID from <code>flatpak list --app</code>. Then open the page by typing <code>file://</code> and the path from the game's message log into the address bar, not by opening it from a file manager.</p>
  </section>

  <section class=""panel"" aria-labelledby=""t-chart"">
    <div class=""ptitle"" id=""t-chart""><span class=""br"">[</span> Reputation over time <span class=""br"">]</span></div>
    <div class=""pctl"" role=""group"" aria-label=""X-axis"">
      x-axis
      <button type=""button"" data-mode=""change"" aria-pressed=""true"">by change</button>
      <button type=""button"" data-mode=""turn"" aria-pressed=""false"">by turn</button>
    </div>
    <div id=""chart""><svg id=""svg"" role=""img"" aria-label=""Line chart of faction reputation over time""></svg><div class=""tip"" id=""tip""></div></div>
    <div class=""ctl"" style=""margin-top:9px"">
      <button type=""button"" class=""lnk"" id=""helpBtn"" aria-expanded=""false"" aria-controls=""help"">How this works</button>
      <span class=""sp""></span>
      <button type=""button"" id=""resetChart"" disabled>Reset chart</button>
    </div>
    <p class=""hint"" id=""help"" hidden>The chart starts with the 15 factions whose opinion of you has moved most, plus every faction that changed in the latest round. Those latest changes are colored; everything else is gray. Each new round puts its factions on the chart, even ones you removed. Click a faction under Standing to add it to the chart or remove it (clicking a line or label here removes it). Hover a faction name to pick out its line. Hover the chart to see what caused each change.</p>
  </section>

  <div class=""cols"">
    <section class=""panel"" aria-labelledby=""t-stand"">
      <div class=""ptitle"" id=""t-stand""><span class=""br"">[</span> Standing <span class=""br"">]</span></div>
      <div class=""pctl""><span id=""shown"" aria-live=""polite""></span><button type=""button"" id=""resetList"" hidden>Reset list</button></div>
      <div class=""ctl"" role=""group"" aria-label=""Filter factions"" style=""margin-bottom:10px"">
        hide
        <button type=""button"" data-hide=""indifferent"" aria-pressed=""false"">indifferent</button>
        <button type=""button"" data-hide=""unchanged"" aria-pressed=""false"">unchanged</button>
      </div>
      <table>
        <thead><tr><th>Faction</th><th class=""n"">Now</th><th class=""n"">Change</th><th>Attitude</th></tr></thead>
        <tbody id=""stand""></tbody>
      </table>
    </section>
    <section class=""panel logpanel"" aria-labelledby=""t-log"">
      <div class=""ptitle"" id=""t-log""><span class=""br"">[</span> Recent changes <span class=""br"">]</span></div>
      <ul class=""log"" id=""log""></ul>
    </section>
  </div>
  <p class=""credit"">This mod was inspired by <a href=""https://github.com/virtualbeck/qud-hud"">Qud HUD</a>.</p>
</div>
<footer><span class=""dot"" id=""dot"" aria-hidden=""true""></span><span id=""status"">Loading…</span></footer>

<script>
{
/* ------------------------------------------------------------------
   Data. In the game, the mod rewrites rep_data.js next to this page
   whenever your reputation changes; the page reloads it every few seconds.
   Opened anywhere else, the page shows the sample below.
------------------------------------------------------------------- */
const SAMPLE = {
  player: ""Yun"", location: ""Grit Gate"", turn: 35210, startTurn: 0,
  factions: [
    [""barathrumites"",""Barathrumites"",0],[""joppa"",""villagers of Joppa"",100],[""mechanimists"",""Mechanimists"",0],
    [""putus"",""Putus Templar"",-100],[""girsh"",""Girsh"",-800],[""dogs"",""dogs"",300],[""apes"",""apes"",0],
    [""snapjaws"",""snapjaws"",-300],[""phyta"",""Consortium of Phyta"",0],[""merchants"",""Merchants' Guild"",0],
    [""seekers"",""Seekers of the Sightless Way"",-100],[""issachari"",""Issachari tribe"",0],[""hindren"",""hindren"",0],
    [""farmers"",""Farmers' Guild"",0],[""fish"",""fish"",0]
  ].map(([id,name,start]) => ({id, name, start, visible:true})),
  events: [
    [1180,""joppa"",100,""Completed quest: What's Eating the Watervine?""],[2450,""snapjaws"",-50,""Killed one of their members""],
    [3020,""mechanimists"",50,""Water ritual: shared a secret""],[4100,""barathrumites"",100,""Completed a quest step""],
    [4100,""joppa"",25,""Completed a quest step""],[5600,""apes"",-100,""Killed one of their members""],
    [6300,""phyta"",50,""Water ritual: shared a secret""],[7750,""mechanimists"",100,""Killed a legendary they dislike""],
    [7750,""seekers"",-50,""Killed a legendary they like""],[9200,""barathrumites"",100,""Water ritual: shared a secret""],
    [10400,""putus"",100,""Completed a quest""],[11800,""hindren"",150,""Completed a quest for the hindren""],
    [12900,""seekers"",-100,""Killed one of their members""],[14100,""mechanimists"",-150,""Water ritual: spent reputation""],
    [15300,""phyta"",50,""Water ritual: shared a secret""],[16700,""barathrumites"",200,""Completed quest: A Canticle for Barathrum""],
    [18200,""girsh"",200,""Used a page from the Annals of Qud""],[19500,""snapjaws"",-100,""Killed one of their members""],
    [20800,""seekers"",-300,""Killed a legendary they like""],[21900,""merchants"",50,""Water ritual: shared a secret""],
    [23400,""putus"",150,""Completed a quest""],[24600,""barathrumites"",100,""Water ritual: shared a secret""],
    [25900,""issachari"",-100,""Killed one of their members""],[27300,""apes"",50,""Water ritual: shared a secret""],
    [28500,""seekers"",-100,""Killed one of their members""],[29800,""mechanimists"",200,""Completed a quest""],
    [31200,""barathrumites"",150,""Killed a legendary they dislike""],[31200,""joppa"",50,""Killed a legendary they dislike""],
    [32500,""hindren"",100,""Completed a quest for the hindren""],[33900,""phyta"",-50,""Water ritual: spent reputation""],
    [35000,""dogs"",-50,""Killed one of their members""]
  ].map(([turn,faction,delta,cause]) => ({turn, faction, delta, cause}))
};

/* Attitude bands: cutoffs from RuleSettings (-600, -250, 250, 600), names from the game's own messages. */
const BANDS = [
  {lo:-Infinity, hi:-600, name:""despised"",    fill:""rgba(224,98,61,.17)""},
  {lo:-600,      hi:-250, name:""disliked"",    fill:""rgba(224,98,61,.07)""},
  {lo:-250,      hi:250,  name:""indifferent"", fill:null},
  {lo:250,       hi:600,  name:""favored"",     fill:""rgba(124,207,90,.07)""},
  {lo:600,       hi:Infinity, name:""loved"",   fill:""rgba(124,207,90,.17)""}
];
const bandOf = v => v <= -600 ? BANDS[0] : v <= -250 ? BANDS[1] : v < 250 ? BANDS[2] : v < 600 ? BANDS[3] : BANDS[4];

// 20 colours for the factions changed in the latest round (one action can move many). The first six are
// the original set; later ones are harder to tell apart, but rounds that large should be rare.
const PALETTE = [""#6fc3d4"",""#e6cf6e"",""#c47fe0"",""#7ccf5a"",""#f08a4b"",""#e86f8f"",
                 ""#4f8fe6"",""#5fd1a8"",""#e05f5f"",""#b8e04a"",""#9c8cff"",""#d9a441"",
                 ""#f2a3c8"",""#3fb3b3"",""#ff9f40"",""#a3d9ff"",""#d07ad0"",""#e8e8a0"",""#c9a27a"",""#8fe08f""];
const fmt = v => (v < 0 ? ""−"" : """") + Math.abs(v).toLocaleString();
const signed = d => (d > 0 ? ""+"" : d < 0 ? ""−"" : ""±"") + Math.abs(d).toLocaleString();
const esc = s => String(s == null ? """" : s).replace(/[&<>""']/g, c => ({""&"":""&amp;"",""<"":""&lt;"","">"":""&gt;"",'""':""&quot;"",""'"":""&#39;""}[c]));
const sel = id => `[data-id=""${window.CSS && CSS.escape ? CSS.escape(id) : id}""]`;

/* ------------------------------ model ------------------------------ */
let D = null, facs = [], byId = new Map(), moments = [], onChart = [];
let lastIds = [], lastKey = """", lastSeen = null, chosen = new Set(), userPicked = false, mode = ""change"", hoverId = null;
const ON_CHART = 15;   // factions charted by default: the biggest movers
// Colour marks the latest round: every faction changed in the most recent turn with a change. The rest are gray.

function ingest(raw){
  D = raw;
  facs = (raw.factions || []).map(f => ({id:String(f.id), name:String(f.name || f.id), start:+f.start || 0, visible:f.visible !== false}));
  byId = new Map(facs.map(f => [f.id, f]));
  // Events carry from/to (from the game) or delta (sample): normalise to from/to.
  const running = new Map(facs.map(f => [f.id, f.start]));
  const events = (raw.events || []).map(e => {
    const id = String(e.faction);
    if (!byId.has(id)){ const f = {id, name:id, start: e.from != null ? +e.from : 0, visible:true}; facs.push(f); byId.set(id, f); running.set(id, f.start); }
    const from = e.from != null ? +e.from : running.get(id);
    const to = e.to != null ? +e.to : from + (+e.delta || 0);
    running.set(id, to);
    return {turn:+e.turn || 0, faction:id, from, to, delta:to - from, cause:e.cause || """", type:e.type || """"};
  }).sort((a,b) => a.turn - b.turn);
  D.events = events;
  // Total movement counts every step: +300 then -300 is 600, not 0.
  facs.forEach(f => { f.movement = 0; f.now = f.start; });
  events.forEach(e => { const f = byId.get(e.faction); f.movement += Math.abs(e.delta); f.now = e.to; });
  // The game also reports current values; trust them for ""now"" if present.
  (raw.factions || []).forEach(rf => { const f = byId.get(String(rf.id)); if (f && rf.now != null) f.now = +rf.now; });
  facs.forEach(f => { f.change = f.now - f.start; });
  // The latest round, biggest change first (so the first colours go to the biggest moves).
  const lastTurn = events.length ? events[events.length - 1].turn : null, roundSum = new Map();
  events.filter(e => e.turn === lastTurn).forEach(e => roundSum.set(e.faction, (roundSum.get(e.faction) || 0) + e.delta));
  lastIds = [...roundSum.keys()].sort((a,b) => Math.abs(roundSum.get(b)) - Math.abs(roundSum.get(a)) || byId.get(a).name.localeCompare(byId.get(b).name));
  lastKey = lastTurn == null ? """" : lastTurn + "":"" + [...lastIds].sort().join("","");
  // Until the player clicks a faction, the chart follows the default. After that, their set is kept, except that
  // a NEW latest round is always added (even factions they removed); removing one afterwards sticks until it changes again.
  if (!userPicked) chosen = defaultChosen();
  else {
    chosen = new Set([...chosen].filter(id => byId.has(id)));
    if (lastKey !== lastSeen) lastIds.forEach(id => chosen.add(id));
  }
  if (lastKey !== lastSeen){ lastSeen = lastKey; saveView(); }
  layout();
}
// Default chart: the 15 biggest movers plus everything in the latest round.
const defaultChosen = () => new Set(byMovement(facs.filter(f => f.movement > 0)).slice(0, ON_CHART).map(f => f.id).concat(lastIds));
const byMovement = list => [...list].sort((a,b) => b.movement - a.movement || Math.abs(b.change) - Math.abs(a.change) || a.name.localeCompare(b.name));
const isCharted = id => chosen.has(id) && byId.has(id);

// Builds the chart's steps from the charted factions only, so hidden factions leave no flat steps.
function layout(){
  onChart = facs.filter(f => chosen.has(f.id));
  const events = D.events.filter(e => chosen.has(e.faction));
  const turns = [...new Set(events.map(e => e.turn))].sort((a,b) => a-b);
  moments = [{i:0, turn:+D.startTurn || 0, events:[]}].concat(turns.map((t,i) => ({i:i+1, turn:t, events:events.filter(e => e.turn === t)})));
  onChart.forEach(f => {
    let cur = f.start; f.vals = [cur]; f.changedAt = new Set();
    moments.slice(1).forEach(m => { m.events.forEach(e => { if (e.faction === f.id){ cur = e.to; f.changedAt.add(m.i); } }); f.vals.push(cur); });
  });
}
// A faction keeps its colour slot within the round even if another one is removed from the chart.
const colorOf = id => { const k = lastIds.indexOf(id); return k < 0 || !chosen.has(id) ? null : PALETTE[k % PALETTE.length]; };

/* ------------------------------ chart ------------------------------ */
const svg = document.getElementById(""svg""), tip = document.getElementById(""tip""), chartEl = document.getElementById(""chart"");
let geo = null;

function render(){
  if (!onChart.length){
    svg.style.height = ""0px""; svg.innerHTML = """"; geo = null;
    let msg = chartEl.querySelector("".empty"");
    if (!msg){ msg = document.createElement(""div""); msg.className = ""empty""; chartEl.appendChild(msg); }
    msg.textContent = D && D.events.length ? ""No factions on the chart. Click a faction under Standing to add it."" : D ? `No reputation changes since tracking started (turn ${(+D.startTurn || 0).toLocaleString()}).` : ""Waiting for data."";
    return;
  }
  const old = chartEl.querySelector("".empty""); if (old) old.remove();
  const W = chartEl.clientWidth, narrow = W < 640, GAP = 14;
  const H = Math.max(420, onChart.length * GAP + 70);
  svg.style.height = H + ""px"";
  const longest = Math.max(...onChart.map(f => (f.name + "" "" + fmt(f.now)).length), 8);
  const m = {l:50, r: narrow ? 116 : Math.min(300, 30 + longest * 7.1), t:11, b:40};
  const pw = W - m.l - m.r, ph = H - m.t - m.b;
  const all = onChart.flatMap(f => f.vals);
  const lo = Math.floor((Math.min(...all, -700) - 50) / 100) * 100;
  const hi = Math.ceil((Math.max(...all, 700) + 50) / 100) * 100;
  const t0 = moments[0].turn, t1 = Math.max(moments[moments.length-1].turn, +D.turn || 0, t0 + 1);
  const xv = i => mode === ""change"" ? m.l + pw * i / Math.max(1, moments.length - 1) : m.l + pw * (moments[i].turn - t0) / (t1 - t0);
  const y = v => m.t + ph * (hi - v) / (hi - lo);
  geo = {m, pw, ph, H, xv, y};

  let s = """";
  BANDS.forEach(b => {
    const top = y(Math.min(b.hi, hi)), bot = y(Math.max(b.lo, lo));
    if (bot <= top) return;
    if (b.fill) s += `<rect x=""${m.l}"" y=""${top}"" width=""${pw}"" height=""${bot-top}"" fill=""${b.fill}""/>`;
    if (bot - top > 20) s += `<text x=""${m.l+8}"" y=""${top+14}"" fill=""#5f7d80"" font-size=""11"">${b.name}</text>`;
  });
  [-600,-250,0,250,600].forEach(v => {
    if (v < lo || v > hi) return;
    s += `<line x1=""${m.l}"" x2=""${m.l+pw}"" y1=""${y(v)}"" y2=""${y(v)}"" stroke=""${v===0?'#2b4a50':'#33565c'}"" ${v===0?'':'stroke-dasharray=""3 4""'}/>`;
    s += `<text x=""${m.l-8}"" y=""${y(v)+4}"" text-anchor=""end"" fill=""#7d9a9a"" font-size=""11"">${fmt(v)}</text>`;
  });
  s += `<text transform=""translate(14 ${m.t+ph/2}) rotate(-90)"" text-anchor=""middle"" fill=""#7d9a9a"" font-size=""11"">reputation</text>`;
  s += `<line x1=""${m.l}"" x2=""${m.l+pw}"" y1=""${m.t+ph}"" y2=""${m.t+ph}"" stroke=""#2b4a50""/>`;
  if (mode === ""change""){
    const step = Math.max(1, Math.ceil((moments.length-1) / Math.max(4, Math.floor(pw/48))));
    for (let i = 0; i < moments.length; i += step) s += `<text x=""${xv(i)}"" y=""${m.t+ph+16}"" text-anchor=""middle"" fill=""#7d9a9a"" font-size=""11"">${i===0?'start':i}</text>`;
    s += `<text x=""${m.l+pw/2}"" y=""${H-4}"" text-anchor=""middle"" fill=""#7d9a9a"" font-size=""11"">changes (each step is a turn when your reputation moved)</text>`;
  } else {
    const span = t1 - t0, raw = span / Math.max(3, Math.floor(pw/90)), mag = Math.pow(10, Math.floor(Math.log10(raw)));
    const tick = [1,2,5,10].map(k => k*mag).find(v => v >= raw);
    for (let t = Math.ceil(t0/tick)*tick; t <= t1; t += tick){
      const lab = t >= 1000 ? (t/1000).toLocaleString() + ""k"" : t.toLocaleString();
      s += `<text x=""${m.l + pw*(t-t0)/span}"" y=""${m.t+ph+16}"" text-anchor=""middle"" fill=""#7d9a9a"" font-size=""11"">${lab}</text>`;
    }
    s += `<text x=""${m.l+pw/2}"" y=""${H-4}"" text-anchor=""middle"" fill=""#7d9a9a"" font-size=""11"">game turns</text>`;
  }
  const pathOf = f => { let d = `M${xv(0)},${y(f.vals[0])}`; for (let i = 1; i < f.vals.length; i++) d += `H${xv(i)}V${y(f.vals[i])}`; return d + `H${m.l+pw}`; };
  [...onChart].sort((a,b) => (colorOf(a.id)?1:0) - (colorOf(b.id)?1:0)).forEach(f => {
    const c = colorOf(f.id);
    s += `<path class=""ln${c ? '' : ' gray'}"" data-id=""${esc(f.id)}"" d=""${pathOf(f)}"" stroke=""${c || '#3e5d62'}"" stroke-width=""${c?2.5:1.5}""/>`;
    if (c) f.changedAt.forEach(i => { s += `<circle class=""ln"" data-id=""${esc(f.id)}"" cx=""${xv(i)}"" cy=""${y(f.vals[i])}"" r=""3.5"" fill=""#0d1b1e"" stroke=""${c}"" stroke-width=""2""/>`; });
  });
  const labs = onChart.map(f => ({f, y0:y(f.now), y:y(f.now)})).sort((a,b) => a.y0 - b.y0 || b.f.now - a.f.now);
  for (let k = 1; k < labs.length; k++) if (labs[k].y - labs[k-1].y < GAP) labs[k].y = labs[k-1].y + GAP;
  for (let k = labs.length - 1; k >= 0; k--){ const max = k === labs.length-1 ? m.t+ph : labs[k+1].y - GAP; if (labs[k].y > max) labs[k].y = max; }
  for (let k = 0; k < labs.length; k++){ const min = k === 0 ? m.t + 6 : labs[k-1].y + GAP; if (labs[k].y < min) labs[k].y = min; }
  const x0 = m.l + pw;
  labs.forEach(({f, y0, y:ly}) => {
    const c = colorOf(f.id);
    const name = narrow && f.name.length > 11 ? f.name.slice(0,10) + ""…"" : f.name;
    s += `<g class=""lab"" data-id=""${esc(f.id)}"" style=""cursor:pointer"">`
       + `<path d=""M${x0},${y0}L${x0+6},${y0}L${x0+12},${ly}"" fill=""none"" stroke=""${c || '#3e5d62'}"" stroke-width=""1""/>`
       + `<rect x=""${x0+12}"" y=""${ly-GAP/2}"" width=""${m.r-14}"" height=""${GAP}"" fill=""transparent""/>`
       + `<text x=""${x0+16}"" y=""${ly+4}"" fill=""${c || '#7d9a9a'}"" font-size=""11.5""><tspan>${esc(name)}</tspan><tspan fill=""${c ? '#cfd8d6' : '#5f7d80'}"" dx=""6"">${fmt(f.now)}</tspan></text></g>`;
  });
  onChart.forEach(f => { s += `<path class=""hit"" data-id=""${esc(f.id)}"" d=""${pathOf(f)}""/>`; });
  s += `<line id=""guide"" x1=""0"" x2=""0"" y1=""${m.t}"" y2=""${m.t+ph}"" stroke=""#6fc3d4"" stroke-opacity="".45"" visibility=""hidden""/>`;
  svg.innerHTML = new DOMParser().parseFromString(`<svg xmlns=""http://www.w3.org/2000/svg"">${s}</svg>`, ""image/svg+xml"").documentElement.innerHTML;
}

function setHover(id){
  if (id === hoverId) return;
  hoverId = id;
  svg.classList.toggle(""dim"", !!id && !!geo && isCharted(id));
  svg.querySelectorAll("".ln, .lab"").forEach(el => el.classList.toggle(""hov"", el.dataset.id === id));
  document.querySelectorAll(""#stand tr"").forEach(tr => tr.classList.toggle(""hov"", tr.dataset.id === id && isCharted(id)));
}

svg.addEventListener(""mousemove"", e => {
  if (!geo) return;
  const r = svg.getBoundingClientRect(), px = e.clientX - r.left, py = e.clientY - r.top, {m, pw, ph, H} = geo;
  const hit = e.target.closest && e.target.closest(""[data-id]"");
  const id = hit ? hit.dataset.id : null;
  setHover(id);
  const guide = svg.querySelector(""#guide"");
  if (px < m.l || px > m.l + pw || py < m.t || py > m.t + ph){ guide.setAttribute(""visibility"",""hidden""); tip.style.display = ""none""; return; }
  let i = 0, bd = Infinity; moments.forEach((mo, k) => { const d = Math.abs(geo.xv(k) - px); if (d < bd){ bd = d; i = k; } });
  const mo = moments[i];
  guide.setAttribute(""x1"", geo.xv(i)); guide.setAttribute(""x2"", geo.xv(i)); guide.setAttribute(""visibility"",""visible"");
  let html;
  if (i === 0) html = `<div class=""h"">Tracking started · turn ${mo.turn.toLocaleString()}</div><div class=""c"">Reputation with each faction at that point.</div>`;
  else {
    html = `<div class=""h"">Change ${i} · turn ${mo.turn.toLocaleString()}</div>`;
    mo.events.forEach(ev => {
      const f = byId.get(ev.faction);
      html += `<div><span style=""color:${colorOf(f.id) || '#cfd8d6'}"">${esc(f.name)}</span> <span class=""${ev.delta>0?'up':'down'}"">${signed(ev.delta)}</span> → ${fmt(ev.to)}<div class=""c"">${esc(causeOf(ev))}</div></div>`;
    });
  }
  if (id && byId.get(id)){ const f = byId.get(id); html += `<div class=""c"" style=""margin-top:6px"">${esc(f.name)}: now ${fmt(f.now)} (${bandOf(f.now).name})</div>`; }
  tip.innerHTML = html; tip.style.display = ""block"";
  const tw = tip.offsetWidth, th = tip.offsetHeight;
  let left = geo.xv(i) + 14; if (left + tw > chartEl.clientWidth) left = geo.xv(i) - tw - 14;
  tip.style.left = Math.max(0, left) + ""px"";
  tip.style.top = Math.min(Math.max(0, py - th/2), H - th) + ""px"";
});
svg.addEventListener(""mouseleave"", () => { tip.style.display = ""none""; setHover(null); const g = svg.querySelector(""#guide""); if (g) g.setAttribute(""visibility"",""hidden""); });
svg.addEventListener(""click"", e => { const hit = e.target.closest && e.target.closest(""[data-id]""); if (hit) toggle(hit.dataset.id); });

const humanize = t => { const s = String(t).replace(/([a-z])([A-Z])/g, ""$1 $2"").replace(/_/g, "" "").toLowerCase(); return s.charAt(0).toUpperCase() + s.slice(1); };
const causeOf = ev => ev.cause ? ev.cause.charAt(0).toUpperCase() + ev.cause.slice(1) : ev.type ? humanize(ev.type) : ""No cause recorded"";

/* ------------------------------ panels ----------------------------- */
const standEl = document.getElementById(""stand"");
// Standing filter. ""Unchanged"" means it never moved since tracking started (a +300/-300 round trip counts as changed).
const hide = {indifferent:false, unchanged:false};

/* Per-game view settings (chart selection and filters), kept in this browser only, keyed by gameId so
   each character has its own. If storage is unavailable (private window, blocked), nothing is saved. */
const VIEW_KEY = ""qudRepTracker.view"";
let gameKey = ""sample"";
function loadView(id){
  gameKey = id == null ? ""sample"" : String(id);
  let v = null;
  try { v = (JSON.parse(localStorage.getItem(VIEW_KEY)) || {})[gameKey] || null; } catch (e) {}
  userPicked = !!(v && Array.isArray(v.chosen));
  chosen = new Set(userPicked ? v.chosen.map(String) : []);
  lastSeen = v && typeof v.lastSeen === ""string"" ? v.lastSeen : null;
  hide.indifferent = !!(v && v.hide && v.hide.indifferent);
  hide.unchanged = !!(v && v.hide && v.hide.unchanged);
}
function saveView(){
  try {
    const all = JSON.parse(localStorage.getItem(VIEW_KEY)) || {};
    all[gameKey] = {chosen: userPicked ? [...chosen] : null, hide: {...hide}, lastSeen, t: Date.now()};
    Object.keys(all).sort((a,b) => all[b].t - all[a].t).slice(20).forEach(k => delete all[k]);   // keep the 20 most recent games
    localStorage.setItem(VIEW_KEY, JSON.stringify(all));
  } catch (e) {}
}
const passes = f => !(hide.indifferent && bandOf(f.now).name === ""indifferent"") && !(hide.unchanged && f.movement === 0);
function renderStanding(){
  const rows = [...facs].sort((a,b) => b.now - a.now).filter(passes);
  const filtered = hide.indifferent || hide.unchanged;
  document.getElementById(""shown"").textContent = filtered ? `${rows.length} of ${facs.length}` : `${facs.length} factions`;
  // ""Reset list"" appears once the list differs from the default: a filter is on or the chart selection was changed.
  document.getElementById(""resetList"").hidden = !(filtered || chartChanged());
  document.querySelectorAll(""[data-hide]"").forEach(b => b.setAttribute(""aria-pressed"", String(hide[b.dataset.hide])));
  document.getElementById(""resetChart"").disabled = !chartChanged();
  if (!rows.length){ standEl.innerHTML = `<tr><td colspan=""4"" class=""quiet"" style=""padding:14px 5px"">No factions match this filter.</td></tr>`; return; }
  standEl.innerHTML = rows.map(f => {
    const c = colorOf(f.id), charted = chosen.has(f.id);
    // Square: colored = changed in the latest round and on the chart; solid gray = on the chart; outline = not on the chart.
    const fill = c || (charted ? '#4d6a6e' : 'transparent'), edge = c || '#4d6a6e';
    return `<tr class=""row on"" tabindex=""0"" data-id=""${esc(f.id)}"" aria-pressed=""${charted}"" title=""${charted ? 'Click to remove from the chart' : 'Click to add to the chart'}"">
      <td class=""fn""><span class=""sw"" style=""background:${fill};border-color:${edge}""></span>${esc(f.name)}</td>
      <td class=""n"">${fmt(f.now)}</td>
      <td class=""n ${f.change>0?'up':f.change<0?'down':'quiet'}"">${f.movement ? signed(f.change) : '—'}</td>
      <td class=""band"">${bandOf(f.now).name}</td></tr>`;
  }).join("""");
}
function renderLog(){
  const evs = D.events.slice(-200).reverse();
  document.getElementById(""log"").innerHTML = evs.length ? evs.map(ev => {
    const f = byId.get(ev.faction), c = colorOf(f.id);
    return `<li><span class=""t"">turn ${ev.turn.toLocaleString()}</span> · <span style=""color:${c || '#cfd8d6'}"">${esc(f.name)}</span> <span class=""${ev.delta>0?'up':'down'}"">${signed(ev.delta)}</span> → ${fmt(ev.to)}<div class=""t"">${esc(causeOf(ev))}</div></li>`;
  }).join("""") : `<li class=""t"">Nothing yet.</li>`;
}
function toggle(id){
  if (!byId.has(id)) return;
  userPicked = true;
  if (chosen.has(id)) chosen.delete(id); else chosen.add(id);
  saveView(); layout(); renderAll();
}
standEl.addEventListener(""click"", e => { const tr = e.target.closest(""tr""); if (tr) toggle(tr.dataset.id); });
standEl.addEventListener(""mouseover"", e => { const tr = e.target.closest(""tr""); setHover(tr ? tr.dataset.id : null); });
standEl.addEventListener(""mouseleave"", () => setHover(null));
standEl.addEventListener(""focusin"", e => { const tr = e.target.closest(""tr""); if (tr) setHover(tr.dataset.id); });
standEl.addEventListener(""focusout"", () => setHover(null));
standEl.addEventListener(""keydown"", e => {
  if (e.key !== ""Enter"" && e.key !== "" "") return;
  const tr = e.target.closest(""tr""); if (!tr) return;
  e.preventDefault(); toggle(tr.dataset.id);
  const again = standEl.querySelector(sel(tr.dataset.id)); if (again) again.focus();
});
document.querySelectorAll(""[data-hide]"").forEach(b => b.addEventListener(""click"", () => { hide[b.dataset.hide] = !hide[b.dataset.hide]; saveView(); renderStanding(); }));
const chartChanged = () => { const d = defaultChosen(); return d.size !== chosen.size || [...d].some(id => !chosen.has(id)); };
const resetChart = () => { userPicked = false; chosen = defaultChosen(); saveView(); layout(); renderAll(); };
document.getElementById(""resetList"").addEventListener(""click"", () => { hide.indifferent = hide.unchanged = false; resetChart(); });   // resetChart saves both
document.getElementById(""resetChart"").addEventListener(""click"", resetChart);
document.getElementById(""helpBtn"").addEventListener(""click"", e => {
  const open = e.currentTarget.getAttribute(""aria-expanded"") !== ""true"";
  e.currentTarget.setAttribute(""aria-expanded"", String(open));
  document.getElementById(""help"").hidden = !open;
});
document.querySelectorAll(""[data-mode]"").forEach(b => b.addEventListener(""click"", () => {
  mode = b.dataset.mode;
  document.querySelectorAll(""[data-mode]"").forEach(x => x.setAttribute(""aria-pressed"", String(x === b)));
  render(); const h = hoverId; hoverId = null; setHover(h);
}));

function renderAll(){
  document.getElementById(""pname"").textContent = D.player || ""Reputation"";
  document.getElementById(""ploc"").textContent = D.location || """";
  document.getElementById(""pturn"").textContent = D.turn != null ? ""turn "" + (+D.turn).toLocaleString() : """";
  render(); renderStanding(); renderLog();
  const h = hoverId; hoverId = null; setHover(h);
}
let rt; window.addEventListener(""resize"", () => { clearTimeout(rt); rt = setTimeout(() => { if (D) render(); }, 80); });

/* ------------------------------ loading ---------------------------- */
const dot = document.getElementById(""dot""), status = document.getElementById(""status"");
function setStatus(kind, text){ dot.className = ""dot"" + (kind ? "" "" + kind : """"); status.textContent = text; }

if (location.protocol === ""file:""){
  // A Flatpak browser opening a file through the document portal sees it under /run/user/<uid>/doc/.
  const sandboxed = /^\/run\/user\/\d+\/doc\//.test(location.pathname);
  let lastWritten = null, lastGame = null, script = null;
  const poll = () => {
    if (script) script.remove();
    script = document.createElement(""script"");
    script.src = ""rep_data.js?"" + Date.now();
    script.onload = () => {
      const data = window.REP_DATA;
      if (!data){ setStatus(""bad"", ""rep_data.js loaded but held no data.""); return; }
      document.getElementById(""sandboxed"").hidden = true;
      if (data.written !== lastWritten){
        if (data.gameId !== lastGame){ loadView(data.gameId); lastGame = data.gameId; }
        lastWritten = data.written; ingest(data); renderAll();
      }
      setStatus(""ok"", `Live · last written ${new Date(data.written).toLocaleTimeString()} · turn ${(+data.turn).toLocaleString()}`);
    };
    script.onerror = () => {
      if (sandboxed && !lastWritten){ document.getElementById(""sandboxed"").hidden = false; setStatus(""bad"", ""This browser is sandboxed and can't see rep_data.js. See the note at the top.""); return; }
      setStatus(""bad"", lastWritten ? ""Can't read rep_data.js right now; showing the last data."" : ""Waiting for the game: start or load a game with the mod enabled."");
    };
    document.head.appendChild(script);
  };
  poll(); setInterval(poll, 3000);
} else {
  loadView(null); ingest(SAMPLE); renderAll();
  setStatus("""", ""Sample data. In the game, this page fills in from the mod's rep_data.js file."");
}
}
</script>
</body>
</html>
";
    }
}
