'use strict';
var fs = require('fs'), path = require('path'), crypto = require('crypto');
module.exports = function (ctx) {
    var live = false, connected = true, enabled = false, pending = false, timer, epoch = 0;
    var misses = 0, retryAt = 0, note = 'Off';
    var dll = path.join(ctx.dir, 'SoundRoute.dll');
    var run = '/usr/share/dotnet/corerun -c /usr/share/dotnet/shared/Microsoft.NETCore.App/2.0.0 ' +
        "'" + dll.replace(/'/g, "'\\''") + "' receiver";
    function unpack() {
        var data = new Buffer(fs.readFileSync(path.join(__dirname, 'payload.b64'), 'utf8'), 'base64');
        if (crypto.createHash('sha256').update(data).digest('hex') !== 'BUILD_SHA256') throw Error('SoundRoute payload mismatch');
        var temp = dll + '.' + crypto.randomBytes(8).toString('hex') + '.tmp';
        fs.writeFileSync(temp, data, {mode:384, flag:'wx'});
        try { fs.renameSync(temp, dll); }
        catch (e) { try { fs.unlinkSync(temp); } catch (ignored) {} throw e; }
    }
    function status() { return {enforce:enabled, target:2, note:note}; }
    function tick(force) {
        if (!live || !connected || !enabled || pending) return;
        var gen = epoch;
        pending = true;
        function valid() { return live && connected && enabled && gen === epoch; }
        function done() { pending = false; if (gen !== epoch) tick(true); }
        Promise.resolve().then(function () {
            if (valid()) return ctx.execute('vconftool get file/private/sound/feature/SpeakerSelection', 3000);
        }).then(function (r) {
            if (!valid()) return;
            var m = r && !r.timed_out && r.exit_code === 0 && /(?:value\s*=|Int32:)\s*(\d+)\b/.exec(r.stdout);
            if (!m) throw Error('Output unavailable');
            if ([2,8,12,17].indexOf(+m[1]) >= 0) { misses = 0; note = 'Receiver connected'; return; }
            if (++misses < 2 && !force) { note = 'Checking output'; return; }
            if (Date.now() < retryAt) { note = 'Waiting before retry'; return; }
            retryAt = Date.now() + 60000;
            return ctx.execute(run, 7000).then(function (result) {
                if (!valid()) return;
                if (!result || result.exit_code !== 0 || result.timed_out) throw Error('Receiver not confirmed');
                misses = 0; note = 'Receiver confirmed';
            });
        }).catch(function (e) { if (valid()) note = e.message; }).then(done, done);
    }
    function reset() {
        epoch++; clearInterval(timer); misses = 0;
        note = enabled ? (connected ? 'Checking output' : 'Waiting for TV') : 'Off';
        if (live && enabled && connected) {
            timer = setInterval(function () { tick(false); }, 8000);
            tick(true);
        }
    }
    function toggle() {
        ctx.config.set({enforce:!enabled, target:2});
        enabled = !enabled; retryAt = 0; reset();
        return {ok:true, note:note};
    }
    return {
        start:function () { unpack(); live = true; enabled = ctx.config.get().enforce === true; reset(); },
        stop:function () { live = false; reset(); },
        onAgent:function (up) { connected = !!up; reset(); },
        status:status,
        card:function () { return {rows:[{id:'lock', label:'Force receiver', value:enabled?'On':'Off'}], choosable:true, note:note}; },
        cardSelect:function (id) { return id === 'lock' ? toggle() : {ok:false}; },
        route:function (req,res,sub) {
            if (sub === 'ui' && req.method === 'GET') {
                res.writeHead(200, {'content-type':'text/html; charset=utf-8','cache-control':'no-store'});
                res.end('<!doctype html><meta name="color-scheme" content="light dark"><body style="font:16px system-ui;margin:2rem"><h2>Audio output</h2><p>Turn off before choosing a different speaker.</p><button id="lock">Force receiver: ' + (enabled?'On':'Off') + '</button><p id="note"></p><script>function show(){fetch("state").then(function(r){return r.json()}).then(function(s){document.getElementById("note").textContent=s.note})}document.getElementById("lock").onclick=function(){this.disabled=true;fetch("toggle",{method:"POST",body:"{}"}).then(function(){location.reload()})};show();setInterval(show,8000)</script>');
                return true;
            }
            if (sub === 'toggle' && req.method === 'POST') toggle();
            else if (sub !== 'state' || req.method !== 'GET') return false;
            res.writeHead(200, {'content-type':'application/json','cache-control':'no-store'});
            res.end(JSON.stringify(status())); return true;
        }
    };
};