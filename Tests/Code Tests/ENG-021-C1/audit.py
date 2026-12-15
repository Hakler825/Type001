"""Offline Unity Test Runner XML and C1 frame analysis. Run with evidence root as argument."""
import csv, hashlib, json, sys
import xml.etree.ElementTree as ET
from pathlib import Path

root = Path(sys.argv[1])
report = {}
for folder in sorted(root.iterdir()):
    if not folder.is_dir() or not list(folder.glob('*.xml')):
        continue
    tests = {}
    for file in folder.glob('*.xml'):
        run = ET.parse(file).getroot()
        cases = list(run.iter('test-case'))
        results = {key:sum(t.get('result') == key for t in cases)
                   for key in ['Passed','Failed','Skipped','Inconclusive']}
        assert len(cases) == int(run.get('total'))
        assert all(int(run.get(k.lower(),0)) == v for k,v in results.items())
        tests[file.name] = dict(total=len(cases), seconds=float(run.get('duration')),
            sha256=hashlib.sha256(file.read_bytes()).hexdigest(), counts=results,
            cases=[dict(name=t.get('name'), result=t.get('result'),
                        seconds=float(t.get('duration')), reason=t.findtext('failure/message'),
                        observations=[s for s in t.findtext('output','').splitlines()
                                      if s.startswith('SIMULATED-INPUT')]) for t in cases])
    frames = {}
    for file in folder.glob('*.csv'):
        rows = list(csv.DictReader(file.open()))
        expired = [r for r in rows if int(r['index']) > int(rows[0]['index'])]
        def first(cond):
            return next((r for r in expired if cond(r)), None)
        nums = sorted(int(p.stem.split('-')[-1]) for p in folder.glob(file.stem+'-*.png'))
        frames[file.stem] = dict(expiry=expired[0],edge=first(lambda r:float(r['x'])>=1139.99),
            reset=first(lambda r:float(r['x'])<=140), count=len(nums),
            gaps=nums[-1]-nums[0]+1-len(nums) if nums else None)
    report[folder.name] = dict(xml=tests, traces=frames)
(root/'summary.json').write_text(json.dumps(report,indent=2)+'\n')
for name,group in report.items():
    for run in group['xml'].values():
        print(name,run['counts'])
        for case in run['cases']:
            print(case['name'],case['result'],(case['reason'] or '')[:105],*case['observations'])
