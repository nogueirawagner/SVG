const fs = require('node:fs');
const { Blob } = require('node:buffer');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const { webcrypto } = require('node:crypto');
const source = fs.readFileSync(require('node:path').join(__dirname, '../SVG.WebApp/wwwroot/js/planejamento-rascunho.js'), 'utf8');
const tick = () => new Promise(r => setImmediate(r));
class CustomEvent extends Event { constructor(type, options = {}) { super(type, options); this.detail = options.detail; } }
(async () => {
    const fields = [
        { name: 'ID', id: 'ID', type: 'hidden', value: '0' },
        { name: 'Versao', id: 'Versao', type: 'hidden', value: '' },
        { name: 'Endereco', id: 'Endereco', type: 'text', value: '' },
        { name: '__rascunhoRevisao', type: 'hidden', value: '' },
        { name: '__RequestVerificationToken', type: 'hidden', value: 'token' }
    ];
    const elements = fields;
    fields.forEach(f => elements[f.name] = f);
    const form = Object.assign(new EventTarget(), {
        elements, dataset: { rascunhoChave: 'teste:0', rascunhoSalvar: '/save', rascunhoRecuperar: '/get' },
        append(input) { fields.push(input); elements[input.name] = input; },
        querySelectorAll() { return []; }
    });
    const status = {};
    const document = Object.assign(new EventTarget(), {
        getElementById(id) { return id === 'planejamento-form' ? form : id === 'rascunho-status' ? status : null; },
        createElement() { return {}; }
    });
    const window = new EventTarget();
    const localStorage = {};
    Object.defineProperties(localStorage, {
        setItem: { value(k,v) { this[k] = v; } }, getItem: { value(k) { return this[k] ?? null; } }, removeItem: { value(k) { delete this[k]; } }
    });
    const dbFiles = new Map();
    const indexedDB = { open() {
        const request = {};
        setImmediate(() => { request.result = { close() {}, transaction() {
            const tx = { objectStore() { return {
                put(value,key) { dbFiles.set(key,value); setImmediate(() => tx.oncomplete()); return {}; },
                get(key) { const r = { result: dbFiles.get(key) }; setImmediate(() => tx.oncomplete()); return r; },
                delete(key) { dbFiles.delete(key); setImmediate(() => tx.oncomplete()); return {}; }
            }; } }; return tx;
        } }; request.onsuccess(); });
        return request;
    } };
    class FormData {
        constructor() { this.values = new Map(fields.map(f => [f.name, f.value])); }
        set(k,v) { this.values.set(k,v); } delete(k) { this.values.delete(k); }
        [Symbol.iterator]() { return this.values[Symbol.iterator](); }
    }
    const location = { href: 'https://example.test/Planejamento/Criar', assign(url) { this.assigned = url; } };
    let requests = [], resolver, fail = false, revision = 0;
    const fetch = async (url, options) => {
        if (url === '/get') return { ok: true, status: 204 };
        requests.push(options.body);
        await new Promise(resolve => { resolver = resolve; });
        return { ok: !fail, status: fail ? 500 : 200, json: async () => fail ? { mensagem: 'Falhou' } : { revisao: String(++revision), atualizadoEm: new Date().toISOString() } };
    };
    const context = vm.createContext({ document, window, localStorage, indexedDB, FormData, location, fetch, Event, CustomEvent,
        crypto: webcrypto, URL, URLSearchParams, Blob, AbortSignal, navigator: { sendBeacon() {} },
        setTimeout: () => 1, clearTimeout() {}, setInterval() {}, confirm: () => false, console });
    vm.runInContext(source, context);
    for (let i=0;i<5;i++) await tick();
    assert.equal(form.inert, false);
    fields.Endereco.value = 'Endereço incompleto';
    form.dispatchEvent(new Event('input'));
    form.dispatchEvent(new Event('planejamento:salvar-rascunho'));
    await tick();
    assert.equal(requests.length, 1);
    assert.equal(requests[0].values.get('Endereco'), 'Endereço incompleto');
    assert.ok(Object.keys(localStorage).length === 1, 'Deve preservar cópia local antes da resposta');
    fields.Endereco.value = 'Alterado durante gravação';
    form.dispatchEvent(new Event('input'));
    form.dispatchEvent(new Event('planejamento:salvar-rascunho'));
    resolver();
    for (let i=0;i<5;i++) await tick();
    assert.equal(requests.length, 2, 'Gravações devem ser serializadas');
    assert.equal(requests[1].values.get('__rascunhoRevisao'), '1');
    resolver();
    for (let i=0;i<5;i++) await tick();
    fields.Endereco.value = 'Última alteração antes de navegar';
    form.dispatchEvent(new Event('input'));
    const link = { href: 'https://example.test/Planejamento', getAttribute: () => '/Planejamento' };
    const click = new Event('click', { cancelable: true });
    Object.defineProperties(click, { target: { value: { closest: () => link } }, button: { value: 0 } });
    document.dispatchEvent(click);
    await tick();
    assert.equal(location.assigned, undefined, 'Não pode navegar antes de confirmar salvamento');
    resolver();
    for (let i=0;i<10;i++) await tick();
    assert.equal(location.assigned, link.href);
    assert.ok(status.textContent.includes('salvo automaticamente'));
    console.log('Rascunho: cópia local, campos incompletos, fila de gravação, revisão e saída por link verificados.');
})().catch(error => { console.error(error); process.exitCode = 1; });
