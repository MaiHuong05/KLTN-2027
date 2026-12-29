// Run: node --test Tests/ghost-attack.test.cjs
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { readFileSync } = require('node:fs');
const { resolve } = require('node:path');
const asset = file => readFileSync(resolve(__dirname, '../Assets', file), 'utf8');
const animations = 'Sprites/cat-knight/animations/crep-bongma';
const clip = asset(`${animations}-atack.anim`);
const controller = asset(`${animations}.controller`);
const combat = asset('Scripts/you-coding/Enemy_Combat.cs');
const movement = asset('Scripts/you-coding/Enemy_Movement.cs');

test('idle and chase can start a swing without restarting the active swing', () => {
  const blocks = controller.split(/^--- /m);
  const attack = blocks.find(block => /^  m_Name: attack\s*$/m.test(block));
  const stateId = attack.match(/^!u!1102 &(-?\d+)/)[1];
  const edges = controller.match(/m_AnyStateTransitions:((?:\s*- \{fileID: -?\d+\})*)/)[1];
  assert.ok(blocks.some(block => {
    const id = block.match(/^!u!1101 &(-?\d+)/)?.[1];
    return id && edges.includes(`{fileID: ${id}}`) &&
      block.includes(`m_DstState: {fileID: ${stateId}}`) &&
      /m_ConditionMode: 1\s+m_ConditionEvent: isAttacking/.test(block) &&
      block.includes('m_CanTransitionToSelf: 0');
  }));
});

test('each swing plays once, samples damage once, then signals completion', () => {
  assert.ok(clip.includes('m_LoopTime: 0'), 'attack clip must not loop');
  assert.deepEqual([...clip.matchAll(/functionName: (\w+)/g)].map(match => match[1]), ['attack', 'FinishAttack']);
  assert.ok(/void attack\(\)/.test(combat) && /void FinishAttack\(\)/.test(movement));
});

test('body contact does not apply damage outside the attack frame', () => {
  assert.ok(!combat.includes('OnCollisionEnter2D'), 'body contact still applies damage');
});
