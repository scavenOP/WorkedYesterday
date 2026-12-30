// Cross-check simulator outputs without using the C# planner.
import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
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
for(const c of samples){
  assert.equal(c.Hidden.length, c.Stratum==='Unlogged'?0:c.Stratum==='Two causes'?2:1);
  assert.equal(new Set(c.Hidden).size,c.Hidden.length);
  assert.equal(c.Flips.length,10);
  assert.ok(c.Changes.length>=3 && c.Changes.length<=10);
  assert.equal(new Set(c.Changes.map(x=>x.Id)).size,c.Changes.length);
  assert.ok(c.Hidden.every(id=>c.Changes.some(x=>x.Id===id)));
  for(const x of c.Changes) assert.equal(x.Allowed,!(c.Stratum==='Irreversible' && c.Hidden.includes(x.Id)));
}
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
  assert.ok(run.Checks>0 && run.Checks<=10);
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
  if(run.Winner!==null){
    assert.equal(run.Winner,run.Leader);
    assert.ok(undone.has(run.Winner));
    assert.equal(run.Trace.slice(-2).filter(x=>x.Works).length,2);
  }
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

// Only the reviewed seed is gated. Other seeds remain usable for exploratory runs.
if (process.argv.includes('--gate')) {
  const input = readFileSync(join(dir, 'inputs.jsonl'), 'utf8').trim().replaceAll('\r', '');
  assert.equal(createHash('sha256').update(input).digest('hex'),
    'c200a1681a9ab682c20c85967e93cf3381917f259cf237c0d1cce001c322c40d',
    'Benchmark inputs changed. Review the seed, generator and baseline together.');
  const planner = runs.filter(r => r.Policy === 'Planner');
  const actual = {
    top: planner.filter(r => r.TopCorrect).length,
    correct: planner.filter(r => r.Correct).length,
    falseVerdicts: planner.filter(r => r.Winner !== null && !r.Correct).length,
    checks: planner.reduce((sum, r) => sum + r.Checks, 0),
    minutes: planner.reduce((sum, r) => sum + r.Minutes, 0),
  };
  const floors = {top: 392, correct: 46};
  const ceilings = {falseVerdicts: 11, checks: 6458, minutes: 74365};
  for (const [key, limit] of Object.entries(floors))
    assert.ok(actual[key] >= limit, `${key} ${actual[key]} below minimum ${limit}`);
  for (const [key, limit] of Object.entries(ceilings))
    assert.ok(actual[key] <= limit, `${key} ${actual[key]} above maximum ${limit}`);
  console.log('Planner regression gate passed for seed 28122026.');
}
