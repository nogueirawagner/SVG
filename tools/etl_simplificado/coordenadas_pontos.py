"""Extrai somente o ponto explícito dos 25 links autorizados, nunca o centro @ da câmera."""
import json, re, urllib.request, urllib.parse
from pathlib import Path
from datetime import datetime, timezone

ROOT=Path('artifacts/etl-selecao-sor-20261206')

def validar(url):
    u=urllib.parse.urlsplit(url)
    hosts={'maps.app.goo.gl','goo.gl','google.com','www.google.com','google.com.br','www.google.com.br','maps.google.com','maps.google.com.br'}
    if u.scheme!='https' or u.hostname not in hosts or u.username or u.password or u.port not in (None,443):
        raise ValueError('Destino não permitido')
    return url

class Redirecionamento(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        validar(newurl)
        return super().redirect_request(req,fp,code,msg,headers,newurl)

def ponto(texto):
    decimal=re.fullmatch(r'\s*([+-]?\d+(?:\.\d+)?)\s*,\s*([+-]?\d+(?:\.\d+)?)\s*',texto)
    if decimal:lat,lon=map(float,decimal.groups())
    else:
        dms=re.fullmatch(r'''\s*(\d+)°\s*(\d+)'\s*([\d.]+)["″]?\s*([NS])\s*[, ]*\s*(\d+)°\s*(\d+)'\s*([\d.]+)["″]?\s*([EW])\s*''',texto,re.I)
        if not dms:return None
        a,b,c,h,d,e,f,j=dms.groups()
        if any(float(x)>=60 for x in [b,c,e,f]):raise ValueError('Minutos/segundos inválidos')
        lat=(float(a)+float(b)/60+float(c)/3600)*(-1 if h.upper()=='S' else 1)
        lon=(float(d)+float(e)/60+float(f)/3600)*(-1 if j.upper()=='W' else 1)
    if not (-90<=lat<=90 and -180<=lon<=180):raise ValueError('Coordenadas fora de faixa')
    return lat,lon

def extrair(url):
    u=urllib.parse.urlsplit(url);candidatos=[]
    q=urllib.parse.parse_qs(u.query)
    for k in ['q','query']:
        for v in q.get(k,[]):
            if (p:=ponto(v)):candidatos.append((p,k,v))
    m=re.search(r'/maps/(?:place|search)/([^/]+)',u.path)
    if m:
        v=urllib.parse.unquote_plus(m[1])
        if (p:=ponto(v)):candidatos.append((p,'ponto no caminho',v))
    if not candidatos:raise ValueError('Nenhum ponto explícito reconhecido; centro da câmera ignorado')
    base=candidatos[0][0]
    if any(abs(p[0]-base[0])>0.00001 or abs(p[1]-base[1])>0.00001 for p,_,_ in candidatos):raise ValueError('Pontos explícitos divergentes')
    return {'Latitude':base[0],'Longitude':base[1]},[{'campo':k,'texto':v} for _,k,v in candidatos]

if __name__=='__main__':
    anteriores=json.loads((ROOT/'coordenadas-api.json').read_text(encoding='utf-8'))
    selecionados=[r for r in anteriores if r.get('motivo','').startswith('Link aponta para coordenadas:')]
    assert len(selecionados)==25
    opener=urllib.request.build_opener(Redirecionamento())
    resultados=[]
    for r in selecionados:
        item={'referencia':r['referencia'],'link':r['link'],'obtidoEm':datetime.now(timezone.utc).isoformat(),'origem':'ponto explícito do link; extração autorizada pelo usuário; sem API ou geocodificação reversa'}
        try:
            with opener.open(urllib.request.Request(validar(r['link']),headers={'User-Agent':'Mozilla/5.0'}),timeout=25) as response:
                destino=validar(response.url)
            item['urlDestino']=destino
            item['resultado'],item['evidencias']=extrair(destino)
            item['status']='coordenadas_do_ponto'
        except Exception as ex:
            item.update(status='pendente',motivo=str(ex))
        resultados.append(item)
        (ROOT/'coordenadas-pontos.json').write_text(json.dumps(resultados,ensure_ascii=False,indent=2),encoding='utf-8')
        print(item['referencia'],item['status'],item.get('motivo',''),flush=True)
