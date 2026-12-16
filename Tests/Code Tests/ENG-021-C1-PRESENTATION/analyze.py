"""Offline checks for the C1 presentation suite. Run from the evidence root."""
import csv, json, sys, hashlib
from pathlib import Path
import xml.etree.ElementTree as ET

root=Path(sys.argv[1])
def audit(folder):
    report={}
    for f in folder.glob('*.xml'):
        run=ET.parse(f).getroot()
        cases=list(run.iter('test-case'))
        assert int(run.get('total'))==len(cases)
        report[f.stem]={'total':len(cases),'seconds':float(run.get('duration')),
            'sha256':hashlib.file_digest(f.open('rb'),'sha256').hexdigest(),
            'cases':{c.get('name'):[c.get('result'),c.findtext('failure/message'),
                [l for l in c.findtext('output','').splitlines() if l.startswith(('C1P ','SIMULATED-INPUT','Full battle','Probe '))]] for c in cases}}
        print(folder.name, f.stem, run.get('passed'), '/',len(cases),run.get('result'))
        for c in cases:
            if c.get('result')!='Passed':
                print(c.get('name'),c.findtext('failure/message','')[:145])
    return report

def events(f):
    rows=list(csv.DictReader(f.open()))
    seen={}
    for j,r in enumerate(rows):
        i=int(r['index'])
        if not i or i in seen: continue
        t=float(r['resolved'])
        target=7.5*i if i<12 else 86.25
        hit=r['hit']=='True'
        previous=seen[i-1]['player'] if i>1 else 50
        seen[i]=dict(index=i,hit=hit,delta=int(r['player'])-previous,player=int(r['player']),
            outcome=r['outcome'],target=target,resolved=t,offset=round(t-target,7),
            priorDSP=float(rows[j-1]['dsp']) if j else None,frame=int(r['frame']))
    return list(seen.values())

def compare(baseline,run):
    differences=[]
    for tag,ev in baseline.items():
        if tag not in run or len(ev)!=len(run[tag]):
            differences.append([tag,'missing or different count']);continue
        for a,b in zip(ev,run[tag]):
            if any(a[k]!=b[k] for k in ('index','hit','delta','player','outcome','target')):
                differences.append([tag,'logical',a,b])
            for e in (a,b):
                threshold=e['target']+(-.065 if e['hit'] else .15)
                # Seven decimal places cannot distinguish a strict crossing rounded to equality.
                if not e['hit'] and e['offset']==.15:
                    e['precisionNote']='expiry rounded to 7 decimals; strict inequality not observable'
                if (e['hit'] and abs(e['offset'])>.15) or (not e['hit'] and e['offset']<.15):
                    differences.append([tag,'window',e])
                if not e['hit'] and e['priorDSP']>threshold+.025:
                    differences.append([tag,'expiry lag',e])
            if abs(a['resolved']-b['resolved'])>.075:
                differences.append([tag,'review frame sampling',a,b])
    return differences

summaries={}
for folder in sorted(root.iterdir()):
    if not folder.is_dir() or not list(folder.glob('*.xml')):continue
    data=audit(folder)
    traces={f.stem:events(f) for f in folder.glob('*.csv') if f.stem in ('fps30','fps60','fps144','override','retry')}
    if traces: data['events']=traces
    summaries[folder.name]=data
for name,data in summaries.items():
    if name.startswith('Run'):
        data['parityFlags']=compare(summaries['Baseline']['events'],data.get('events',{}))
        print(name, 'parity flags',len(data['parityFlags']))
(root/'measurements.json').write_text(json.dumps(summaries,indent=2)+'\n')
