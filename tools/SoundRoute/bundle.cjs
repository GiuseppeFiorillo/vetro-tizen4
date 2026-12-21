'use strict';
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const dir = path.resolve(__dirname, '../../app/examples/plugins/audio-lock');
const manifest = require(path.join(dir, 'manifest.json'));
const dll = fs.readFileSync(path.join(__dirname, 'bin/Release/netcoreapp2.0/SoundRoute.dll'));
const files = {'index.js': fs.readFileSync(path.join(dir, 'index.js'), 'utf8').replace('BUILD_SHA256', crypto.createHash('sha256').update(dll).digest('hex')),
    'payload.b64': dll.toString('base64')};
fs.writeFileSync(path.join(__dirname, 'bin/audio-lock.vplugin'), JSON.stringify({format:'vetro-plugin', version:1, manifest, files}));