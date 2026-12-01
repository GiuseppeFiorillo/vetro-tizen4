'use strict';
const assert = require('assert').strict;
const cp = require('child_process');
const control = require('../service/control.js');
for (const key of ['XF86DiscretSourceTV', 'XF86DiscretHDMI1', 'XF86AudioRaiseVolume', 'XF86AudioLowerVolume', 'XF86AudioMute', 'XF86More']) {
    const command = control.legacyKeyCommand(key);
    assert.ok(command.includes('uint32:0 string:' + key) && command.includes('uint32:1 string:' + key));
    const fake = command.replace('[ -x /usr/bin/input_keyevent ]', 'false').split('/usr/bin/dbus-send').join('echo');
    const r = cp.spawnSync('sh', ['-c', fake], {encoding: 'utf8'});
    assert.equal(r.status, 0, r.stderr);
    assert.equal(r.stdout.trim().split('\n').length, 2, 'a press and a release');
    const modern = command.replace('[ -x /usr/bin/input_keyevent ]', 'true').replace('/usr/bin/input_keyevent', 'echo');
    assert.equal(cp.spawnSync('sh', ['-c', modern], {encoding: 'utf8'}).stdout.trim(), key);
}
for (const bad of ['Return;reboot', '$(reboot)', 'Unknown', '__proto__']) {
    assert.equal(control.legacyKeyCommand(bad), null, 'only fixed key names reach the shell');
}
assert.equal(control.injectCommand('Return'), '/usr/bin/input_keyevent Return', 'other profiles unchanged');
assert.equal(control.injectCommand('Return', true), control.legacyKeyCommand('Return'));
console.log('PASS Kant-M2 key fallback: modern tool or D-Bus press/release, with bounded native names');
