'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const crypto = require('node:crypto');
const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'vetro-route-'));
const fixture = Buffer.from('inert fixture, not a DLL');
const source = fs.readFileSync(path.join(__dirname, '../examples/plugins/audio-lock/index.js'), 'utf8');
fs.writeFileSync(path.join(dir,'payload.b64'),fixture.toString('base64'));
fs.writeFileSync(path.join(dir,'index.js'),source.replace('BUILD_SHA256',crypto.createHash('sha256').update(fixture).digest('hex')));
const flush = () => new Promise(resolve => setImmediate(resolve));
const oldInterval = global.setInterval, oldClear = global.clearInterval;
let tick, state={}, route=2, reads=0, changes=0;
const shard=require(path.join(dir,'index.js'))({dir,config:{get:()=>state,set:value=>{state=value;}},execute:async cmd=>{
    if (cmd.startsWith('vconftool get ')) {reads++;return {exit_code:0,stdout:'SpeakerSelection, value = '+route+' (Int32)'};}
    assert.match(cmd,/SoundRoute\.dll' receiver$/);changes++;return {exit_code:0};
}});
(async()=>{
    global.setInterval=(fn,ms)=>{assert.equal(ms,8000);tick=fn;return 1;};
    global.clearInterval=()=>{tick=null;};
    try {
        shard.start();await flush();assert.equal(reads,0);
        shard.cardSelect('lock');await flush();assert.equal(reads,1);
        for(route of [8,12,17,-1]){tick();await flush();}
        assert.equal(changes,0);
        route=0;tick();await flush();assert.equal(changes,0);
        tick();await flush();assert.equal(changes,1);
        tick();await flush();tick();await flush();assert.equal(changes,1);
        shard.onAgent(false);assert.equal(tick,null);
        shard.onAgent(true);await flush();assert.equal(changes,1);
        shard.cardSelect('lock');assert.equal(state.enforce,false);assert.equal(tick,null);
        console.log('PASS receiver lock: opt-in, unknown and combined routes, debounce, cooldown, reconnect and stop');
    } finally {
        shard.stop();global.setInterval=oldInterval;global.clearInterval=oldClear;
        fs.rmSync(dir,{recursive:true,force:true});
    }
})().catch(e=>{console.error(e);process.exitCode=1;});