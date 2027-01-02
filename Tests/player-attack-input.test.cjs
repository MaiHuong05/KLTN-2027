// Static regression check; Play Mode still needs verification.
// Run: node --test Tests/player-attack-input.test.cjs
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { readFileSync } = require('node:fs');
const { resolve } = require('node:path');
const read = file => readFileSync(resolve(__dirname, '..', file), 'utf8');

test('player attack polls the project Input System action, not legacy Input', () => {
  const source = read('Assets/Scripts/you-coding/PlayerMovement.cs');
  assert.doesNotMatch(source, /\bInput\.GetButtonDown\s*\(/);
  assert.match(source, /InputSystem\.actions/);
  assert.match(source, /FindAction\("Player\/Attack"/);
  assert.match(source, /if\s*\(attackAction\.WasPressedThisFrame\(\)\)\s*\{\s*playerCombat\.Attack\(\);/);
});

test('project action asset provides Player/Attack', () => {
  const path = 'Assets/Scenes/InputSystem_Actions.inputactions';
  const guid = read(`${path}.meta`).match(/^guid: (\w+)/m)[1];
  assert.ok(read('ProjectSettings/EditorBuildSettings.asset').includes(guid));
  const player = JSON.parse(read(path)).maps.find(map => map.name === 'Player');
  assert.ok(player.actions.some(action => action.name === 'Attack' && action.type === 'Button'));
  assert.ok(player.bindings.some(binding => binding.action === 'Attack' && binding.path));
});
