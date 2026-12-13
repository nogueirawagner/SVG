(() => {
    'use strict';
    const prefixo = 'svg-planejamento-recuperacao:';
    const temConteudo = captura => Boolean(captura.arquivos?.length || captura.estado?.controles?.some(c => {
        const nome = c.nome || c.id || '';
        if (nome.startsWith('__') || ['ID','Versao','ExibirPlanejamentoCompleto','Situacao'].includes(nome)) return false;
        if (['checkbox','radio'].includes(c.tipo)) return c.marcado;
        return Boolean(c.valor?.trim() && !['false','False'].includes(c.valor));
    }) || JSON.parse(captura.assinatura || '[]')?.[1]?.length);
    const abrirBanco = () => new Promise((resolve, reject) => {
        const pedido = indexedDB.open('svg-planejamento-recuperacao', 1);
        pedido.onupgradeneeded = () => pedido.result.createObjectStore('arquivos');
        pedido.onsuccess = () => resolve(pedido.result);
        pedido.onerror = () => reject(pedido.error);
    });
    const arquivosLocais = async (chave, valor, excluir = false) => {
        const banco = await abrirBanco();
        try {
            return await new Promise((resolve, reject) => {
                const transacao = banco.transaction('arquivos', valor !== undefined || excluir ? 'readwrite' : 'readonly');
                const tabela = transacao.objectStore('arquivos');
                const pedido = excluir ? tabela.delete(chave) : valor !== undefined ? tabela.put(valor, chave) : tabela.get(chave);
                transacao.oncomplete = () => resolve(pedido.result);
                transacao.onerror = transacao.onabort = () => reject(transacao.error);
            });
        } finally { banco.close(); }
    };
    const concluido = document.getElementById('rascunho-concluido');
    if (concluido) {
        const chave = concluido.dataset.chave;
        if (chave.startsWith(prefixo)) {
            try {
                localStorage.removeItem(chave);
                localStorage.setItem(chave.slice(0, chave.lastIndexOf(':') + 1) + 'concluido', concluido.dataset.quando);
            } catch { /* A gravação no servidor já foi concluída. */ }
            arquivosLocais(chave, undefined, true).catch(() => {});
        }
    }
    const recuperacaoIndex = document.getElementById('rascunho-local-index');
    if (recuperacaoIndex) {
        try {
            const escopoIndex = prefixo + recuperacaoIndex.dataset.chave + ':';
            const confirmado = localStorage.getItem(escopoIndex + 'concluido') || '';
            recuperacaoIndex.hidden = !Object.keys(localStorage).some(k => {
                if (!k.startsWith(escopoIndex) || k.endsWith(':concluido')) return false;
                try {
                    const c = JSON.parse(localStorage.getItem(k));
                    const data = Date.parse(c.atualizadoEm);
                    return temConteudo(c) && data > Date.parse(confirmado || '1970-01-01') && Date.now() - data < 7 * 86400000;
                } catch { return false; }
            });
        }
        catch { /* O navegador pode bloquear armazenamento local. */ }
    }
    const form = document.getElementById('planejamento-form');
    if (!form) return;
    const status = document.getElementById('rascunho-status');
    const escopo = prefixo + form.dataset.rascunhoChave + ':';
    const chave = escopo + crypto.randomUUID();
    const revisao = form.elements.__rascunhoRevisao;
    const localInput = document.createElement('input');
    localInput.type = 'hidden'; localInput.name = '__rascunhoLocal'; localInput.value = chave; form.append(localInput);
    const ignorados = new Set(['__RequestVerificationToken', '__rascunhoRevisao', '__rascunhoLocal']);
    let pronto = false, enviando = false, encerrando = false, conflito = false, saindo = false, timer;
    let salvo = '', localSeguro = false, fila = Promise.resolve(), tarefaAlvo = Promise.resolve();
    const aviso = (texto, erro = false) => { status.textContent = texto; status.className = erro ? 'text-danger small' : 'form-text'; };
    const capturar = () => {
        const controles = [...form.elements].filter(c => !ignorados.has(c.name) && c.type !== 'file' && !['submit','button'].includes(c.type) && (c.name || c.id))
            .map(c => ({ nome: c.name, id: c.id, tipo: c.type, valor: c.value, marcado: c.checked }));
        const colecoes = {};
        form.querySelectorAll('[data-colecao]').forEach(c => colecoes[c.id] = [...c.children].map(r => ({ existente: r.dataset.existente === 'true', removivel: Boolean(r.querySelector('[data-remover]')), nome: r.querySelector('.nome-alvo')?.textContent })));
        const arquivos = [...form.querySelectorAll('input[type=file]')].flatMap(c => [...c.files].map(file => ({ campo: c.name, file })));
        const estado = { controles, colecoes };
        const assinatura = JSON.stringify([estado, arquivos.map(a => [a.campo,a.file.name,a.file.size,a.file.lastModified])]);
        return { estado, arquivos, assinatura, atualizadoEm: new Date().toISOString(), versao: form.elements.Versao.value };
    };
    const copiarLocal = captura => {
        try {
            if (!temConteudo(captura)) {
                localStorage.removeItem(chave);
                fila = fila.catch(() => {}).then(() => arquivosLocais(chave, undefined, true));
                return true;
            }
            localStorage.setItem(chave, JSON.stringify({ ...captura, arquivos: undefined, revisao: revisao.value }));
            // File/Blob permanece no IndexedDB, sem converter imagens/vídeos em texto.
            fila = fila.catch(() => {}).then(() => arquivosLocais(chave, captura.arquivos));
            fila.then(() => { localSeguro = true; }).catch(() => { localSeguro = false; aviso('Não foi possível guardar os anexos neste navegador. Aguarde a confirmação do servidor antes de sair.', true); });
            return true;
        } catch { localSeguro = false; aviso('Não foi possível guardar uma cópia neste navegador. Aguarde o salvamento no servidor.', true); return false; }
    };
    const dadosEnvio = captura => {
        const dados = new FormData(form);
        dados.set('__interface', JSON.stringify(captura.estado));
        dados.delete('__rascunhoLocal');
        return dados;
    };
    const salvar = async () => {
        if (!pronto || encerrando || conflito) return false;
        await tarefaAlvo;
        if (enviando) { await enviando; return salvar(); }
        const captura = capturar();
        if (captura.assinatura === salvo) return true;
        copiarLocal(captura);
        const dados = dadosEnvio(captura);
        aviso('Salvando rascunho…');
        enviando = (async () => {
            try {
                const resposta = await fetch(form.dataset.rascunhoSalvar, { method: 'POST', body: dados, signal: AbortSignal.timeout(120000) });
                if (resposta.redirected) throw new Error('Sua sessão expirou. O conteúdo permanece na cópia local; entre novamente para salvar no servidor.');
                const resultado = await resposta.json();
                if (!resposta.ok) {
                    if (resposta.status === 409) conflito = true;
                    throw new Error(resultado.mensagem || 'Não foi possível salvar no servidor. Não feche a tela sem conferir a cópia local.');
                }
                revisao.value = resultado.revisao;
                salvo = captura.assinatura;
                if (capturar().assinatura === salvo) {
                    copiarLocal(captura);
                    aviso('Rascunho salvo automaticamente às ' + new Date(resultado.atualizadoEm).toLocaleTimeString('pt-BR') + '.');
                }
                return true;
            } catch (erro) { aviso(erro.message, true); return false; }
            finally { enviando = false; }
        })();
        return enviando;
    };
    const salvarTudo = async () => {
        do { if (!await salvar()) return false; }
        while (capturar().assinatura !== salvo);
        return true;
    };
    const alterar = () => {
        if (!pronto || encerrando) return;
        if (capturar().assinatura === salvo) return;
        localSeguro = false;
        copiarLocal(capturar());
        clearTimeout(timer); timer = setTimeout(salvar, 1500);
    };
    form.addEventListener('input', alterar);
    form.addEventListener('change', alterar);
    form.addEventListener('click', () => setTimeout(alterar, 0));
    form.addEventListener('planejamento:tarefa', e => { tarefaAlvo = e.detail; });
    form.addEventListener('planejamento:salvar-rascunho', () => { alterar(); salvar(); });
    setInterval(() => { if (pronto && !encerrando) salvar(); }, 15000);
    const aoOcultar = () => {
        if (!pronto || encerrando) return;
        const captura = capturar();
        if (captura.assinatura === salvo) return;
        copiarLocal(captura);
        // Beacon é somente uma última tentativa: payloads grandes e encerramentos forçados
        // não são garantidos pelo navegador. O salvamento ocorre antes, durante a edição.
        if (!enviando && !conflito && !captura.arquivos.length) {
            const dados = dadosEnvio(captura);
            const texto = new URLSearchParams([...dados].filter(([,v]) => typeof v === 'string'));
            if (new Blob([texto.toString()]).size < 60000) navigator.sendBeacon(form.dataset.rascunhoSalvar, texto);
        }
    };
    document.addEventListener('visibilitychange', () => { if (document.visibilityState === 'hidden' && pronto && !encerrando && capturar().assinatura !== salvo) { copiarLocal(capturar()); salvar(); } });
    window.addEventListener('pagehide', aoOcultar);
    window.addEventListener('beforeunload', e => {
        if (pronto && !encerrando && capturar().assinatura !== salvo) { e.preventDefault(); e.returnValue = ''; }
    });
    window.addEventListener('pageshow', e => { if (e.persisted) { encerrando = false; location.reload(); } });
    document.addEventListener('click', async e => {
        const link = e.target.closest('a[href]');
        if (!link || e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey || link.download || link.target === '_blank' || link.getAttribute('href').startsWith('#')) return;
        const url = new URL(link.href, location.href);
        if (!['http:','https:'].includes(url.protocol)) return;
        e.preventDefault();
        if (!pronto || saindo) return;
        saindo = true; form.inert = true;
        const sucesso = await salvarTudo();
        await fila.catch(() => {});
        if (!sucesso && !confirm(localSeguro ? 'Não foi possível confirmar o salvamento no servidor. Há uma cópia neste navegador. Deseja sair mesmo assim?' : 'O salvamento não foi confirmado. Sair pode perder informações. Deseja sair?')) { saindo = false; form.inert = false; return; }
        encerrando = true; location.assign(url.href);
    });
    form.addEventListener('submit', async e => {
        if (e.defaultPrevented || encerrando) return;
        e.preventDefault();
        if (saindo) return;
        saindo = true; form.inert = true;
        const botao = e.submitter;
        await salvarTudo(); await fila.catch(() => {});
        encerrando = true;
        if (botao?.name) {
            const escolha = document.createElement('input'); escolha.type = 'hidden'; escolha.name = botao.name; escolha.value = botao.value; form.append(escolha);
        }
        HTMLFormElement.prototype.submit.call(form);
    });
    const restaurar = async (estado, arquivos) => {
        form.dispatchEvent(new CustomEvent('planejamento:restaurar', { detail: estado }));
        const porCampo = new Map();
        for (const arquivo of arquivos) {
            if (!porCampo.has(arquivo.campo)) porCampo.set(arquivo.campo, new DataTransfer());
            porCampo.get(arquivo.campo).items.add(arquivo.file);
        }
        for (const [nome, transferencia] of porCampo) {
            const campo = [...form.querySelectorAll('input[type=file]')].find(c => c.name === nome);
            if (campo) { campo.files = transferencia.files; campo.dispatchEvent(new Event('change', { bubbles: true })); }
        }
    };
    (async () => {
        form.inert = true;
        try {
            let servidor;
            const resposta = await fetch(form.dataset.rascunhoRecuperar);
            if (resposta.redirected || !resposta.ok) throw new Error('Não foi possível consultar o rascunho. Verifique sua sessão/conexão antes de sair da tela.');
            if (resposta.status !== 204) servidor = await resposta.json();
            revisao.value = servidor?.revisao || '';
            const candidatos = Object.keys(localStorage).filter(k => k.startsWith(escopo)).flatMap(k => { try { return [{ chave: k, ...JSON.parse(localStorage.getItem(k)) }]; } catch { return []; } })
                .filter(c => temConteudo(c) && c.atualizadoEm && Date.parse(c.atualizadoEm) > Date.parse(localStorage.getItem(escopo + 'concluido') || '1970-01-01') && Date.now() - new Date(c.atualizadoEm).getTime() < 7 * 86400000).sort((a,b) => b.atualizadoEm.localeCompare(a.atualizadoEm));
            const local = candidatos[0];
            const usarLocal = local && (!servidor || Date.parse(local.atualizadoEm) > Date.parse(servidor.atualizadoEm));
            const estado = usarLocal ? local.estado : servidor?.campos?.__interface?.[0] ? JSON.parse(servidor.campos.__interface[0]) : null;
            const versao = usarLocal ? local.versao : servidor?.campos?.Versao?.[0];
            if (estado) {
                if (versao !== form.elements.Versao.value) {
                    conflito = true; pronto = true;
                    aviso('Há uma cópia de recuperação de uma versão anterior. Ela foi preservada, mas não aplicada sobre o planejamento atualizado. Confira a versão atual. Novas alterações ficarão na cópia local até salvar o planejamento.', true);
                    return;
                }
                const arquivos = usarLocal ? await arquivosLocais(local.chave) || [] : (servidor.arquivos || []).map(a => ({ campo: a.campo,
                    file: new File([Uint8Array.from(atob(a.conteudo), c => c.charCodeAt(0))], a.nome, { type: a.tipo }) }));
                await restaurar(estado, arquivos);
                aviso('Rascunho recuperado. Continue o preenchimento; o salvamento é automático.');
            } else aviso('Salvamento automático ativo. Dados incompletos também serão preservados.');
            salvo = estado ? '' : capturar().assinatura;
            pronto = true;
            if (estado) { copiarLocal(capturar()); await fila; if (usarLocal) { localStorage.removeItem(local.chave); await arquivosLocais(local.chave, undefined, true); } await salvar(); }
        } catch (erro) { aviso(erro.message || 'Não foi possível recuperar o rascunho.', true); pronto = true; }
        finally {
            form.inert = false;
            form.dispatchEvent(new Event('planejamento:pronto'));
        }
    })();
})();
