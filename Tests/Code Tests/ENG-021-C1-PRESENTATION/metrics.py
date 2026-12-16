"""Derive human-readable metrics from archived traces, keeping samples around the D8 boundary."""
import json, csv, re, sys
from pathlib import Path
root=Path(sys.argv[1])
raw=json.loads((root/'measurements.json').read_text())
def rows(f):
    with f.open() as stream: return list(csv.DictReader(stream))
def write(name,records):
    with (root/name).open('w',newline='') as f:
        writer=csv.DictWriter(f,fieldnames=list(records[0]))
        writer.writeheader()
        writer.writerows(records)
flashes=[]; parity=[]; boundary=[]; actions=[]
for name,run in raw.items():
    if not name.startswith('Run'): continue
    for key,events in run['events'].items():
        base=raw['Baseline']['events'][key]
        for before,after in zip(base,events):
            same=all(before[k]==after[k] for k in ('index','hit','delta','player','outcome','target'))
            parity.append(dict(run=name,scenario=key,event=after['index'],same=same,hit=after['hit'],
                delta=after['delta'],dominance=after['player'],outcome=after['outcome'],
                target=after['target'],baseline=before['resolved'],presentation=after['resolved'],
                diffMs=round((after['resolved']-before['resolved'])*1000,4),
                previousBaseline=before['priorDSP'],previousPresentation=after['priorDSP']))
        rec=rows(root/name/(key+'.csv'))
        if key in ('fps30','fps60'):
            j=next(i for i,r in enumerate(rec) if float(r['dsp'])>=84.375)
            for r in rec[j-2:j+2]: boundary.append(dict(run=name,scenario=key,**r))
            end=next(r for r in rec if r['index']=='12' and float(r['x'])>=1140)
            boundary.append(dict(run=name,scenario=key,**end))
    for key,test in run.items():
        if 'presentation-' not in key: continue
        for case,(_,_,outputs) in test['cases'].items():
            for line in outputs:
                if not line.startswith('C1P '):continue
                parts=line.split()
                values=dict(v.split('=',1) for v in parts[2:] if '=' in v)
                if 'inputX' in values: actions.append(dict(run=name,scenario=parts[1],**values));continue
                target=.25 if parts[1]=='override' else .15
                seconds=float(values['seconds'])
                interval=float(values['lastFrame'])
                flashes.append(dict(run=name,scenario=parts[1],targetMs=target*1000,
                    withinFrame=target-.000001<=seconds<=target+interval+.000001,**values))
write('pulses.csv',flashes);write('events.csv',parity);write('boundary.csv',boundary);write('navigation.csv',actions)
for name in sorted({r['run'] for r in flashes}):
    for tag in ('fps30','fps60','fps144','override'):
        group=[r for r in flashes if r['run']==name and r['scenario']==tag]
        f=[float(r['fps']) for r in group];d=[1000*float(r['seconds']) for r in group]
        print(name,tag,len(group),round(sum(f)/len(f),2),round(min(d),3),round(max(d),3))
print('events',len(parity),'matching',sum(t['same'] for t in parity),'max delta ms',max(abs(t['diffMs']) for t in parity))
print('pulses',len(flashes),'within',sum(t['withinFrame'] for t in flashes))
