"""Usage: python3 fake_data.py <events 1-4> [out/rep_data.js]. Writes data in the exact shape RepTracker.cs emits."""
# Writes rep_data.js in exactly the shape RepTracker.cs BuildData() emits.
import json, sys, time
n = int(sys.argv[1])
facs = [("Barathrumites","Barathrumites",0),("Joppa","villagers of Joppa",100),("Mechanimists","Mechanimists",0),
        ("Girsh","Girsh",-800),("Seekers","Seekers of the Sightless Way",-100),("Dogs","dogs",300)]
evs = [(1180,"Joppa",100,200,"Quest","for completing What's Eating the Watervine?"),
       (4100,"Barathrumites",0,100,"",""),
       (7750,"Seekers",-100,-150,"Kill","for killing <Svardym> & co"),
       (9200,"Barathrumites",100,250,"WaterRitual","")][:n]
now = {f[0]: f[2] for f in facs}
for e in evs: now[e[1]] = e[3]
def js(s): return json.dumps(s).replace('<','\\u003c').replace('>','\\u003e').replace('&','\\u0026')
out = ('window.REP_DATA = {"written":%d,"gameId":%s,"player":%s,"location":%s,"turn":%d,"startTurn":%d,"factions":[%s],"events":[%s]};\n' % (
  int(time.time()*1000), js("g1"), js("Yun"), js("Joppa"), 9500 if n>3 else 8000, 12,
  ",".join('{"id":%s,"name":%s,"start":%d,"now":%d,"visible":true}' % (js(i),js(nm),s,now[i]) for i,nm,s in facs),
  ",".join('{"turn":%d,"faction":%s,"from":%d,"to":%d,"type":%s,"cause":%s}' % (t,js(f),a,b,js(ty),js(c)) for t,f,a,b,ty,c in evs)))
open(sys.argv[2] if len(sys.argv) > 2 else 'rep_data.js','w').write(out)
