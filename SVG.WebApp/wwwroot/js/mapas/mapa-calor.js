(function (root) {
    'use strict';
    const raioTerra = 6378137;
    // Grade geográfica fixa, independente da ordem dos dados e do centro da tela.
    function agruparAreas(pontos, metros = 200, incluirPontos = false) {
        if (!Number.isFinite(metros) || metros <= 0) throw new Error('Tamanho de área inválido.');
        const passoLat = metros / raioTerra * 180 / Math.PI;
        const grupos = new Map();
        pontos.forEach(p => {
            const { lat, lng } = p.posicao;
            if (!Number.isFinite(lat) || !Number.isFinite(lng) || Math.abs(lat) > 90 || Math.abs(lng) > 180) return;
            const peso = p.peso ?? 1;
            if (!Number.isFinite(peso) || peso <= 0) return;
            const linha = Math.floor((lat + 90) / passoLat);
            const sul = -90 + linha * passoLat, norte = Math.min(90, sul + passoLat);
            const meioLat = (sul + norte) / 2;
            const passoLng = Math.min(360, passoLat / Math.max(0.000001, Math.cos(meioLat * Math.PI / 180)));
            const longitude = lng === 180 ? -180 : lng;
            const coluna = Math.floor((longitude + 180) / passoLng);
            const oeste = -180 + coluna * passoLng, leste = Math.min(180, oeste + passoLng);
            const chave = `${linha}:${coluna}`;
            if (!grupos.has(chave)) grupos.set(chave, { sul, norte, oeste, leste, quantidade: 0 });
            grupos.get(chave).quantidade += peso;
            if (incluirPontos) (grupos.get(chave).pontos ??= []).push(p);
        });
        return [...grupos.values()];
    }
    function tamanhoArea(zoom) {
        // Pelo menos 72 pixels por área, arredondando para múltiplos de 200 m.
        const alvo = 156543.03392 / 2 ** zoom * 72;
        return 200 * 2 ** Math.max(0, Math.ceil(Math.log2(alvo / 200)));
    }
    function criar(google, mapa, aoAtualizar, aoMostrarDetalhes) {
        class CamadaCalor extends google.maps.OverlayView {
            constructor() { super(); this.pontos = []; this.ativo = false; }
            onAdd() {
                this.container = document.createElement('div');
                this.container.style.cssText = 'position:absolute;pointer-events:none';
                this.getPanes().overlayMouseTarget.append(this.container);
            }
            draw() {
                if (!this.container) return;
                this.container.replaceChildren();
                const metros = tamanhoArea(mapa.getZoom() ?? 5);
                const areas = agruparAreas(this.pontos, metros, true);
                const maximo = Math.max(1, ...areas.map(a => a.quantidade));
                const projecao = this.getProjection();
                areas.forEach(area => {
                    const nw = projecao.fromLatLngToDivPixel(new google.maps.LatLng(area.norte, area.oeste));
                    const se = projecao.fromLatLngToDivPixel(new google.maps.LatLng(area.sul, area.leste));
                    if (!nw || !se) return;
                    const largura = Math.max(1, se.x - nw.x), altura = Math.max(1, se.y - nw.y);
                    const intensidade = area.quantidade / maximo;
                    const matiz = Math.round(55 * (1 - intensidade));
                    // A grade continua contando os pontos, mas não delimita visualmente o calor.
                    // Halos sobrepostos chegam a transparência total antes da borda.
                    const centroX = (nw.x + se.x) / 2, centroY = (nw.y + se.y) / 2;
                    const bloco = document.createElement('div');
                    bloco.setAttribute('aria-hidden', 'true');
                    bloco.style.cssText = `position:absolute;left:${centroX}px;top:${centroY}px;width:${largura * 2}px;height:${altura * 2}px;transform:translate(-50%,-50%);border-radius:50%;background:radial-gradient(ellipse closest-side,hsla(${matiz},100%,48%,.65) 0%,hsla(${matiz},100%,50%,.48) 25%,hsla(${matiz},100%,52%,.22) 50%,hsla(${matiz},100%,55%,.06) 72%,hsla(${matiz},100%,55%,0) 100%)`;
                    const numero = document.createElement('button');
                    numero.type = 'button';
                    numero.textContent = String(area.quantidade);
                    numero.style.cssText = `position:absolute;left:${centroX}px;top:${centroY}px;transform:translate(-50%,-50%);z-index:1;background:rgba(255,255,255,.95);color:#202020;border:1px solid #803000;border-radius:20px;padding:3px 8px;font:bold 14px system-ui;box-shadow:0 1px 4px #5558`;
                    numero.setAttribute('aria-label', `${area.quantidade} planejamento(s) nesta área`);
                    numero.style.pointerEvents = 'auto';
                    numero.style.cursor = 'pointer';
                    const mostrar = () => aoMostrarDetalhes?.(area.pontos, { lat: (area.norte + area.sul) / 2, lng: (area.oeste + area.leste) / 2 });
                    numero.addEventListener('mouseenter', mostrar);
                    numero.addEventListener('focus', mostrar);
                    numero.addEventListener('click', e => { e.stopPropagation(); mostrar(); });
                    google.maps.OverlayView.preventMapHitsAndGesturesFrom(numero);
                    this.container.append(bloco, numero);
                });
                aoAtualizar?.({ metros, maximo, areas: areas.length });
            }
            onRemove() { this.container?.remove(); this.container = null; }
            atualizar(pontos, ativo) {
                this.pontos = pontos;
                if (this.ativo !== ativo) { this.ativo = ativo; this.setMap(ativo ? mapa : null); }
                if (ativo) this.draw();
            }
        }
        return new CamadaCalor();
    }
    root.SvgMapaCalor = { criar, agruparAreas, tamanhoArea };
    if (typeof module !== 'undefined') module.exports = { agruparAreas, tamanhoArea };
})(typeof window !== 'undefined' ? window : globalThis);
