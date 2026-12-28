// Cross-check simulator outputs without using the C# planner.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';

const dir = process.argv[2] ?? '.artifacts/benchmark';
const rows = file => readFileSync(join(dir,file),'utf8').trim().split(/\r?\n/).map(line=>JSON.parse(line));
const samples = rows('inputs.jsonl');
const runs = rows('runs.jsonl');
assert.equal(samples.length,1200);
assert.equal(runs.length,3600);
const inputs = new Map(samples.map(x=>[x.Id,x]));
assert.equal(inputs.size,1200);
for(const s of ['Immediate','Intermittent','Delayed','Irreversible','Unlogged','Two causes']){
  assert.equal(samples.filter(c=>c.Stratum===s).length,200);
}
const seen = new Set();
for(const run of runs){
  const c = inputs.get(run.Id);
  assert.equal(c.Stratum,run.Stratum);
  assert.ok(['Newest','Random','Planner'].includes(run.Policy));
  seen.add(run.Id+'/'+run.Policy);
  const eligible = c.Changes.filter(x=>x.Allowed);
  const order = run.Policy==='Newest'
    ? eligible.sort((a,b)=>Date.parse(b.At)-Date.parse(a.At)||a.Id-b.Id).map(x=>x.Id)
    : c.Order.filter(id=>eligible.some(x=>x.Id===id));
  const undone = new Set();
  let clock=0, experiments=0;
  assert.equal(run.Trace.length,run.Checks);
  assert.ok(run.Checks<=10);
  for (const [index,step] of run.Trace.entries()){
    if(step.Ids.length){
      assert.ok(step.Ids.length<=3);
      if(run.Policy!=='Planner') assert.deepEqual(step.Ids,[order[experiments]]);
      experiments++;
    }
    let wait=0;
    for(const id of step.Ids){
      const change=eligible.find(x=>x.Id===id);
      assert.ok(change && !undone.has(id));
      undone.add(id);
      clock+=change.Minutes;
      wait=Math.max(wait,change.Delay);
    }
    if(index) clock+=5;
    clock+=1+wait;
    assert.equal(step.Minute,clock);
    const recovered=c.Hidden.length>0 && c.Hidden.every(id=>undone.has(id));
    assert.equal(step.Works,recovered!==c.Flips[index]);
  }
  assert.equal(clock,run.Minutes);
  assert.equal(experiments,run.Experiments);
  assert.equal(undone.size,run.Undone);
  assert.equal(run.Correct,c.Hidden.length===1 && c.Hidden[0]===run.Winner);
  assert.equal(run.TopCorrect,c.Hidden.length===1 && c.Hidden[0]===run.Leader);
}
assert.equal(seen.size,3600);
for(const p of ['Planner','Newest','Random']){
  const a=runs.filter(r=>r.Policy===p);
  console.log(p,{top:a.filter(r=>r.TopCorrect).length,issued:a.filter(r=>r.Winner!==null).length,
    correct:a.filter(r=>r.Correct).length,checks:a.reduce((s,r)=>s+r.Checks,0),
    minutes:a.reduce((s,r)=>s+r.Minutes,0),groups:a.filter(r=>r.Undone>r.Experiments).length});
}
console.log('Verified all 3,600 traces.');
