'use strict';
const assert = require('node:assert/strict');
const sources = require('../service/input-sources');
const writer = require('../service/source-cache-write');
const icon = '/usr/share/resources/image/icon/r_icon_device/r_icon_device_l_discplayer.png';
const original = Buffer.from(JSON.stringify({
    HDMI3: {SourceType:15, EditName:'Original', EditIconPath:{}, OrgIconPath:'original.png'},
    'HDMI3/0': {SourceType:15, EditIconPath:{}},
    HDMI4: {SourceType:16, EditName:'Unchanged', EditIconPath:{}}
}));

(async () => {
    let cache = original, writes = 0, failAfterWrite = false;
    const execute = async () => ({exit_code:0, stdout:cache.toString('base64')+'\n'+icon+'\n'});
    const replace = writer.replace;
    writer.replace = async (exec, before, after) => {
        assert.equal(exec, execute);
        assert.deepEqual(cache, before);
        cache = after; writes++;
        if (failAfterWrite) { failAfterWrite = false; throw Error('readback failed'); }
    };
    try {
        const options = await sources.metaOptions(execute,15);
        assert.deepEqual(options.icons,[icon]);
        const meta = {name:'  Blu-ray  přehrávač ',iconPath:icon,revision:options.revision};
        await assert.rejects(sources.setMeta(execute,15,{...meta,revision:'stale'}),/changed/);
        await assert.rejects(sources.setMeta(execute,15,{...meta,iconPath:icon+'.bak'}),/Unknown device/);
        await assert.rejects(sources.setMeta(execute,0,meta),/Invalid HDMI/);
        await assert.rejects(sources.setMeta(execute,15,{...meta,name:'__proto__'}),/Invalid input/);
        assert.equal(writes,0);
        failAfterWrite=true;
        await assert.rejects(sources.setMeta(execute,15,meta),/readback failed/);
        assert.deepEqual(cache,original);
        assert.equal(writes,2);
        await sources.setMeta(execute,15,meta);
        const result=JSON.parse(cache);
        for (const k of ['HDMI3','HDMI3/0']) {
            assert.equal(result[k].EditName,'Blu-ray přehrávač');
            assert.equal(result[k].EditIconPath[result[k].EditName],icon);
            assert.equal(result[k].IconPath,icon);
        }
        assert.equal(result.HDMI3.OrgIconPath,'original.png');
        assert.deepEqual(result.HDMI4,JSON.parse(original).HDMI4);
        await assert.rejects(sources.setMeta(execute,15,meta),/changed/);
        await assert.rejects(replace(execute,original,Buffer.alloc(8193)),/size/);
        console.log('PASS Kant HDMI metadata: stale forms, allowlist, readback, rollback and both HDMI keys');
    } finally { writer.replace=replace; }
})().catch(e=>{console.error(e);process.exitCode=1;});