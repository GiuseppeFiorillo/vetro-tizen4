'use strict';
// Only the observed Kant-M2 CSFS store. Never accept a path from an HTTP request.
var file = '/opt/usr/home/owner/apps_rw/com.samsung.tv.csfs/data/.sourceCache';
var label = 'User::Pkg::com.samsung.tv.csfs';
var crypto = require('crypto');
function hash(data) { return crypto.createHash('sha256').update(data).digest('hex'); }
function replace(execute, original, next) {
    if (!Buffer.isBuffer(original) || !original.length || original.length > 8192 || !Buffer.isBuffer(next) || !next.length || next.length > 8192) {
        return Promise.reject(Error('Unsupported cache size'));
    }
    var tmp = file + '.vetro-' + crypto.randomBytes(12).toString('hex');
    var write = 'process.setgid(100);process.setuid(5001);require("fs").writeFileSync("' + tmp +
        '",new Buffer("' + next.toString('base64') + '","base64"),{flag:"wx",mode:420})';
    var commit = 'process.setgid(100);process.setuid(5001);var fs=require("fs");' +
        'if(require("crypto").createHash("sha256").update(fs.readFileSync("' + file + '")).digest("hex")!=="' + hash(original) + '")process.exit(1);' +
        'fs.renameSync("' + tmp + '","' + file + '")';
    function check(path, bytes) {
        return 'test -f ' + path + ' && test ! -L ' + path + ' && test "$(readlink -f ' + path + ')" = ' + path + ' && test "$(stat -c %u:%g:%a ' + path + ')" = 5001:100:644 && ' +
            'chsmack ' + path + ' | grep -Fq \'access="' + label + '"\' && ' +
            'test "$(sha256sum ' + path + ' | cut -d" " -f1)" = ' + hash(bytes);
    }
    var cmd = 'set -e; trap "rm -f ' + tmp + '" EXIT; ' + check(file, original) + ' || exit 1; ' +
        'node -e \'' + write + '\'; chsmack -a ' + label + ' ' + tmp + '; ' + check(tmp, next) +
        ' || exit 1; node -e \'' + commit + '\'; ' + check(file, next) + ' || exit 1';
    return execute(cmd, 10000).then(function (r) {
        if (!r || r.exit_code !== 0 || r.timed_out) throw Error('CSFS write or verification failed');
    });
}
module.exports = {replace: replace, revision: hash};