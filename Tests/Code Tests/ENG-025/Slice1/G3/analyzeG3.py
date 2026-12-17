from pathlib import Path
import re,xml.etree.ElementTree as E,csv,hashlib,sys
root=Path(sys.argv[1])
dest=Path('Tests/Code Tests/ENG-025/Slice1/G3')
dest.mkdir(exist_ok=True)
p=Path('Unity/Prototype002').resolve()
summary=['Run,UTC start,UTC end,Passed,Seconds']
cases=['Run,Test,Result']
edge=['Run,Mode,EdgeFrame,ResetFrame,DSP,FrameSeconds,PeakFlashStartsPerSecond']
stats=['Run,Case,FPS,PulseSeconds,LabelSeconds']
files=['Run,Artifact,Bytes,SHA256']
names=set()
for d in sorted(root.iterdir()):
 if not d.is_dir():continue
 f,=d.glob('*.xml')
 s=f.read_text(encoding='utf-8-sig')
 for prefix in (str(p),p.as_posix()):s=s.replace(prefix+chr(92),'').replace(prefix+'/','')
 s=re.sub(r'Saving results to: .*?([^\\/]+\.xml)',r'Saving results to: \1',s)
 s=re.sub(r'(?i)[a-z]:[\\/][^\r\n"<)]*','[path]',s)
 s='\n'.join(l.rstrip() for l in s.strip().splitlines())+'\n'
 x=E.fromstring(s)
 tests=x.findall('.//test-case')
 assert int(x.get('passed'))==len(tests)==int(x.get('total'))
 (dest/f.name).write_bytes(s.encode())
 summary.append(','.join([d.name]+[x.get(a) for a in ('start-time','end-time','passed','duration')]))
 for t in tests:
  n=t.get('fullname')
  cases.append(f'{d.name},"{n}",{t.get("result")}')
  if d.name.startswith('R3'):names.add(n)
 for row in sorted(set(re.findall(r'SIMULATED-INPUT (\w+) fps=([\d.]+) pulse=([\d.]+) label=([\d.]+)',s))):
  stats.append(','.join([d.name,*row]))
 for a in sorted(d.glob('seam-*.csv')):
  rows=list(csv.DictReader(a.open()))
  i=next(i for i,r in enumerate(rows) if float(r['dsp'])>=88.125)
  e,z=rows[i:i+2]
  assert float(e['x'])==1140 and float(z['x'])==140 and int(z['frame'])==int(e['frame'])+1
  pulses=[float(r['clock']) for j,r in enumerate(rows) if r['flash']=='True' and rows[j-1]['flash']=='False']
  assert len(pulses)==12
  peak=max(sum(0<=b-a<1 for b in pulses) for a in pulses)
  edge.append(','.join([d.name,a.stem,e['frame'],z['frame'],e['dsp'],e['unscaledDeltaTime'],str(peak)]))
 for a in sorted(d.iterdir()):
  if a.suffix in ['.png','.csv']:files.append(f'{d.name},{a.name},{a.stat().st_size},{hashlib.sha256(a.read_bytes()).hexdigest()}')
assert len(names)==49 and len(cases)==122 and len(edge)==21
for name,rows in [('runs',summary),('cases',cases),('edges',edge),('metrics',stats),('local-files',files)]:
 (dest/(name+'.csv')).write_bytes(('\n'.join(rows)+'\n').encode())
print(len(names),len(cases)-1,len(edge)-1,len(stats)-1)
