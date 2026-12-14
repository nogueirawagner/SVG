(function (root) {
    'use strict';
    function normalizar(texto) {
        return (texto || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').toUpperCase()
            .replace(/[^A-Z0-9]+/g, ' ').replace(/\b(Q[NSLR]?[A-Z]{0,2})(\d+)/g, '$1 $2')
            .replace(/\b(QD|QDR|Q)\b/g, 'QUADRA').replace(/\bR\b/g, 'RUA')
            .replace(/\bST\b/g, 'SETOR').replace(/\b(CONJ|CJ)\b/g, 'CONJUNTO')
            .replace(/\bAV\b/g, 'AVENIDA').replace(/\b0+(\d+)/g, '$1').trim();
    }
    function quadra(texto) {
        return texto.match(/\b(?:QUADRA|Q[A-Z]{1,3}) \d+[A-Z]?\b/)?.[0];
    }
    function mesmaRua(p, local, distancia) {
        const endereco = ' ' + normalizar(p.Endereco) + ' ';
        const descricao = normalizar(local.endereco?.split(',')[0]);
        const rua = normalizar(local.logradouro) || descricao.split(' SETOR ')[0];
        // O Google pode retornar apenas o conjunto como logradouro. A busca abrange a quadra inteira.
        const bloco = quadra(rua) || (!/\b(RUA|AVENIDA|ALAMEDA|TRAVESSA)\b/.test(rua) && quadra(descricao));
        if (bloco) {
            if (quadra(endereco) !== bloco) return false;
            const setor = texto => texto.match(/\bSETOR (NORTE|SUL|LESTE|OESTE)\b/)?.[1];
            const escolhido = setor(descricao + ' ' + rua);
            if (escolhido && setor(endereco) && escolhido !== setor(endereco)) return false;
            return distancia(local.ponto, {lat:p.Latitude, lng:p.Longitude}) <= 3000;
        }
        if (!rua || !endereco.includes(' ' + rua + ' ')) return false;
        const regiao = normalizar(local.bairro || local.cidade);
        if (regiao && endereco.includes(' ' + regiao + ' ')) return true;
        // Cadastros históricos podem omitir bairro ou município.
        return distancia(local.ponto, {lat:p.Latitude, lng:p.Longitude}) <= 3000;
    }
    function iniciar(campo, lista, status, selecionar) {
        let timer, pedido, sessao;
        function fechar() {
            clearTimeout(timer);
            pedido?.abort();
            lista.hidden = true;
            lista.replaceChildren();
        }
        async function consultar(url, dados) {
            pedido = new AbortController();
            const signal = pedido.signal;
            try {
                const resposta = await fetch(url + '?' + new URLSearchParams({...dados, sessao}), {signal});
                const resultado = await resposta.json();
                if (!resposta.ok) throw new Error(resultado.mensagem);
                if (!signal.aborted) return resultado;
            } catch (e) {
                if (!signal.aborted) status.textContent = e instanceof TypeError || e instanceof SyntaxError
                    ? 'Não foi possível consultar o Google Maps. Tente novamente.' : e.message;
            }
        }
        async function sugerir(texto) {
            sessao ||= crypto.randomUUID();
            status.textContent = 'Buscando endereços…';
            const itens = await consultar(campo.dataset.sugerir, {texto});
            if (!itens) return;
            status.textContent = itens.length ? 'Selecione um endereço.' : 'Nenhum endereço encontrado.';
            if (!itens.length) return;
            for (const item of itens) {
                const botao = document.createElement('button');
                botao.type = 'button';
                botao.className = 'list-group-item list-group-item-action';
                const icone = document.createElement('i');
                icone.className = 'bi bi-geo-alt me-2 text-muted';
                botao.append(icone, item.descricao);
                botao.onclick = async () => {
                    fechar();
                    campo.value = item.descricao;
                    campo.focus();
                    status.textContent = 'Localizando endereço…';
                    const resultado = consultar(campo.dataset.selecionar, {placeId:item.placeId});
                    sessao = null;
                    const local = await resultado;
                    if (!local) return;
                    status.textContent = 'Google Maps · ' + local.endereco;
                    selecionar({...local, ponto:{lat:local.latitude, lng:local.longitude}});
                };
                lista.append(botao);
            }
            const credito = document.createElement('img');
            credito.src = 'https://maps.gstatic.com/mapfiles/api-3/images/powered-by-google-on-white3.png';
            credito.alt = 'Google Maps';
            credito.className = 'align-self-end m-2';
            lista.append(credito);
            lista.hidden = false;
        }
        campo.oninput = () => {
            fechar();
            selecionar(null);
            const texto = campo.value.trim();
            status.textContent = texto && texto.length < 3 ? 'Digite pelo menos 3 caracteres.' : '';
            if (texto.length >= 3) timer = setTimeout(() => sugerir(texto), 350);
        };
        campo.parentElement.addEventListener('keydown', e => {
            if (e.key === 'Escape') { fechar(); campo.focus(); }
            if (!lista.hidden && ['ArrowDown','ArrowUp'].includes(e.key)) {
                e.preventDefault();
                const botoes = [...lista.querySelectorAll('button')];
                const i = botoes.indexOf(e.target);
                botoes[(i + (e.key === 'ArrowDown' ? 1 : -1) + botoes.length) % botoes.length].focus();
            }
        });
        document.addEventListener('click', e => { if (!campo.parentElement.contains(e.target) && !lista.hidden) fechar(); });
        return () => { fechar(); sessao = null; campo.value = ''; status.textContent = ''; };
    }
    root.SvgBuscaEndereco = {iniciar, mesmaRua};
    if (typeof module !== 'undefined') module.exports = root.SvgBuscaEndereco;
})(typeof window !== 'undefined' ? window : globalThis);
