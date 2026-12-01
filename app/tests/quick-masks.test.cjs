'use strict';
// The upstream privacy switches use runtime masks, reapplied by Vetro rather than an AT-HUB hook.
const assert = require('assert').strict;
const qw = require('../service/quick-wins.js');
function fixture(initial, absent) {
    let saved = JSON.stringify(initial || {});
    const units = {}, apps = {'org.tizen.was-appsync': 'false', 'org.tizen.was-appupdate': 'true'}, calls = [];
    qw.MASK_IDS.forEach(id => qw.MASK_WINS[id].units.forEach(u => { units[u] = absent ? 'not-found' : 'loaded'; }));
    const execute = async cmd => {
        const sh = Buffer.from(cmd.split(' ')[1], 'base64').toString(); calls.push(sh);
        if (sh.includes('echo "AU|')) return {exit_code: 0, stdout: 'AU|value = 1 (Int32)\n' +
            Object.keys(units).map(u => 'LS|' + u + '|' + units[u] + '|inactive').join('\n') + '\n' +
            Object.keys(apps).map(a => 'DA|' + a + '|' + apps[a]).join('\n')};
        if (sh.includes('SELECT app_id')) return {exit_code: 0, stdout: Object.keys(apps).filter(a => apps[a] === 'false').join('\n')};
        for (const m of sh.matchAll(/systemctl (unmask|mask) --runtime ([^\n>|;]+)/g))
            m[2].trim().split(/\s+/).forEach(u => { if (units[u] && units[u] !== 'not-found') units[u] = m[1] === 'mask' ? 'masked' : 'loaded'; });
        const pk = /for id in (.*?); do pkgcmd (-D|-A)/.exec(sh);
        if (pk) pk[1].split(' ').forEach(a => { apps[a] = pk[2] === '-D' ? 'true' : 'false'; });
        return {exit_code: 0, stdout: ''};
    };
    const io = {readFileSync: () => saved, writeFileSync: (p, d) => { saved = d; }, renameSync() {}};
    return {w: new qw.Wins(execute, {fs: io}), units, apps, calls};
}
(async () => {
    assert.ok(!qw.MASK_WINS.remotesupport.units.some(u => /remotepc/.test(u)));
    let f = fixture({}, true);
    assert.equal((await f.w.read()).wins.remotesupport.status, 'unavailable');
    await assert.rejects(f.w.apply('remotesupport', true), /Not on this TV/);
    f = fixture();
    for (const id of qw.MASK_IDS) {
        assert.equal((await f.w.apply(id, true)).status, 'on');
        assert.ok(qw.MASK_WINS[id].units.every(u => f.units[u] === 'masked'));
        assert.equal((await f.w.apply(id, false)).status, 'off');
        assert.ok(qw.MASK_WINS[id].units.every(u => f.units[u] === 'loaded'));
    }
    assert.equal(f.apps['org.tizen.was-appsync'], 'false', 'only the app Vetro disabled is enabled again');
    assert.equal(f.apps['org.tizen.was-appupdate'], 'true', 'previously disabled apps stay disabled');
    f = fixture({wifipresence: true});
    const did = []; await f.w.bootMasks(did);
    assert.deepEqual(did, ['wifipresence']);
    assert.equal(f.units['wifi-presence.service'], 'masked');
    assert.ok(f.calls.every(c => !/systemctl mask (?!--runtime)|parseinfo\.sh/.test(c)));
    assert.equal(qw.maskState('wifipresence', {wifipresence: true}, {apps: {}, fwUnits: {
        'wifi-presence.path': {load: 'masked', active: 'active'}, 'wifi-presence.service': {load: 'loaded', active: 'active'}
    }}).status, 'partial');
    console.log('PASS privacy masks: availability, apply/undo, owned delivery apps, runtime boot pass and partial readback');
})().catch(e => { console.error(e); process.exitCode = 1; });
