"""Resolve pontos explícitos dos links ALVO, sem centro de câmera/reverse geocoding."""
import concurrent.futures
import json
import re
import urllib.parse
import urllib.request
from datetime import datetime, timezone
from pathlib import Path
from coordenadas_pontos import validar, Redirecionamento, extrair

ROOT=Path(__file__).resolve().parents[2]
DIR=ROOT/'artifacts/etl-soe-ii-20261211'

def extract_point(dest):
    if '/dir/' in urllib.parse.urlsplit(dest).path:
        raise ValueError('Link de rota, não de um ponto ALVO.')
    try:
        return extrair(dest)
    except ValueError:
        # Accept only a single explicit place marker, never @ viewport/Street View.
        decoded=urllib.parse.unquote(dest)
        pairs=set(re.findall(r'!3d(-?\d+(?:\.\d+)?)!4d(-?\d+(?:\.\d+)?)',decoded))
        if '/maps/place/' not in decoded or len(pairs)!=1:raise
        lat,lon=map(float,next(iter(pairs)))
        if not (-90<=lat<=90 and -180<=lon<=180):raise ValueError('Coordenadas inválidas.')
        return dict(Latitude=lat,Longitude=lon),[dict(campo='marcador único !3d/!4d do local',texto=f'{lat}, {lon}')]

def resolve(row):
    link=row['proposta'].get('Link_Endereco_Alvo')
    item=dict(referencia=row['referencia'],link=link,obtidoEm=datetime.now(timezone.utc).isoformat())
    if not link:
        return item|dict(status='pendente',motivo='Múltiplos endereços ou ausência de link inequívoco ALVO no resumo; análise manual.')
    try:
        opener=urllib.request.build_opener(Redirecionamento())
        with opener.open(urllib.request.Request(validar(link),headers={'User-Agent':'Mozilla/5.0'}),timeout=25) as response:
            dest=validar(response.url)
        item['urlDestino']=dest
        item['resultado'],item['evidencias']=extract_point(dest)
        item['status']='coordenadas_do_ponto'
        item['origem']='Ponto explícito do link ALVO; sem geocodificação reversa e sem usar centro @ da câmera.'
    except Exception as ex:
        item.update(status='pendente',motivo=str(ex))
    return item

def main():
    records=json.loads((DIR/'Consolidacao_Planejamentos_SOE_II.json').read_text(encoding='utf8'))['registros']
    path=DIR/'coordenadas-pontos.json'
    cached={r['referencia']:r for r in json.loads(path.read_text(encoding='utf8'))} if path.exists() else {}
    results=[]; pending=[]
    for r in records:
        if r.get('confirmacaoUsuario',{}).get('campos',{}).get('Latitude') is not None:
            results.append(dict(referencia=r['referencia'],link=r['proposta']['Link_Endereco_Alvo'],status='confirmado_usuario',resultado={k:r['proposta'][k] for k in ['Latitude','Longitude']},origem='Confirmação explícita do usuário em 13/12/2026'))
            continue
        old=cached.get(r['referencia'])
        if old and old.get('urlDestino') and old.get('link')==r['proposta'].get('Link_Endereco_Alvo'):
            try:
                old['resultado'],old['evidencias']=extract_point(old['urlDestino'])
                old.update(status='coordenadas_do_ponto',origem='Ponto explícito do link ALVO; centro da câmera ignorado.')
            except ValueError:pass
        if old and old.get('status')=='coordenadas_do_ponto' and old.get('link')==r['proposta'].get('Link_Endereco_Alvo'):results.append(old)
        else:pending.append(r)
    with concurrent.futures.ThreadPoolExecutor(max_workers=5) as pool:
        for item in pool.map(resolve,pending):
            results.append(item)
            path.write_text(json.dumps(sorted(results,key=lambda x:x['referencia']),ensure_ascii=False,indent=2),encoding='utf8')
            print(item['referencia'],item['status'],item.get('motivo',''),flush=True)
    assert len(results)==len(records)

if __name__=='__main__':main()
