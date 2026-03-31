# Bibliotecas Utilizadas no Projeto

> Apenas bibliotecas verificadas como ativas e funcionando em 2026.

---

## Decisões Adotadas

| Tarefa | Biblioteca | Versão verificada | Tipo |
|--------|-----------|-------------------|------|
| Download YouTube | `yt-dlp` | 2026.3.17 | Não-oficial (reverse-eng.) |
| Upload YouTube | `google-api-python-client` | 2.193.0 | **Oficial Google** |
| Upload TikTok | `tiktok-uploader` | 1.2.0 | Playwright-based |
| Upload Instagram | `playwright` (script próprio) | 1.58.0 | Automação de browser |

Todos os workers são **Python 3.10+**. C# faz a orquestração via RabbitMQ e chama os scripts Python como processos filhos.

---

## Por que automação de browser para TikTok e Instagram?

| Plataforma | Problema da API oficial |
|-----------|------------------------|
| TikTok | App precisa passar auditoria — conteúdo fica **privado** até aprovação (sem prazo) |
| Instagram | Exige conta Business + Página do Facebook + revisão da Meta |

---

## 1. Download do YouTube — `yt-dlp`

**Última versão:** 2026.3.17 | **Downloads/semana:** ~1,5 milhão | **Stars:** ~154k

```bash
pip install yt-dlp
```

```python
import yt_dlp

opts = {
    'outtmpl': '%(id)s.%(ext)s',
    'format': 'bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]',
    'merge_output_format': 'mp4',
}
with yt_dlp.YoutubeDL(opts) as ydl:
    info = ydl.extract_info('https://www.youtube.com/watch?v=VIDEO_ID')
    # info['id'], info['title'], info['duration'] disponíveis aqui
```

**Requisitos:** Python 3.10+. Manter sempre atualizado — YouTube combate ativamente bots.

---

## 2. Upload para YouTube — `google-api-python-client`

**Última versão:** 2.193.0 | Mantido pelo Google | Releases semanais

```bash
pip install google-api-python-client google-auth-oauthlib google-auth-httplib2
```

**Quota:** 10.000 unidades/dia. Um upload custa ~1.600 unidades → ~6 uploads/dia no plano padrão.

**Auth:** OAuth 2.0 — fluxo de consentimento do usuário, token salvo em arquivo.

```python
import os
from googleapiclient.discovery import build
from googleapiclient.http import MediaFileUpload
from google.oauth2.credentials import Credentials
from google_auth_oauthlib.flow import InstalledAppFlow
from google.auth.transport.requests import Request

SCOPES = [
    'https://www.googleapis.com/auth/youtube.upload',
    'https://www.googleapis.com/auth/youtube',
]
TOKEN_FILE = os.environ['YOUTUBE_TOKEN_PATH']
SECRETS_FILE = os.environ['YOUTUBE_SECRETS_PATH']


def get_youtube_client():
    creds = None
    if os.path.exists(TOKEN_FILE):
        creds = Credentials.from_authorized_user_file(TOKEN_FILE, SCOPES)
    if not creds or not creds.valid:
        if creds and creds.expired and creds.refresh_token:
            creds.refresh(Request())
        else:
            flow = InstalledAppFlow.from_client_secrets_file(SECRETS_FILE, SCOPES)
            creds = flow.run_local_server(port=0)
        with open(TOKEN_FILE, 'w') as f:
            f.write(creds.to_json())
    return build('youtube', 'v3', credentials=creds)


def upload_youtube(video_path: str, thumbnail_path: str, title: str,
                   description: str, tags: list[str]) -> dict:
    youtube = get_youtube_client()

    request = youtube.videos().insert(
        part='snippet,status',
        body={
            'snippet': {
                'title': title,
                'description': description,
                'tags': tags,
                'categoryId': '22',  # People & Blogs
            },
            'status': {'privacyStatus': 'public'},
        },
        media_body=MediaFileUpload(video_path, chunksize=-1, resumable=True),
    )
    response = request.execute()
    video_id = response['id']

    # Thumbnail — requer conta YouTube verificada (número de telefone)
    if thumbnail_path and os.path.exists(thumbnail_path):
        youtube.thumbnails().set(
            videoId=video_id,
            media_body=MediaFileUpload(thumbnail_path),
        ).execute()

    return {'status': 'published', 'platform': 'youtube', 'video_id': video_id}
```

---

## 3. Upload para TikTok — `tiktok-uploader`

**Última versão:** 1.2.0 (fev/2026) | Usa Playwright internamente | Python 3.10+

Esta biblioteca já encapsula o Playwright — não precisa escrever automação do zero.

```bash
pip install tiktok-uploader
playwright install chromium
```

### Exportar sessão (uma única vez por conta)

```bash
# Abre browser visível para fazer login manualmente
tiktok-uploader --login --browser chromium
# Salva cookies em ~/.tiktok-uploader/cookies.txt por padrão
```

Ou via código, apontando para um diretório customizado:

```python
from tiktok_uploader.auth import AuthBackend

# Exporta sessão interativamente
auth = AuthBackend(cookies=os.environ['TIKTOK_COOKIES_PATH'])
auth.authenticate_agent()
```

### Upload

```python
import json, os, sys, logging
from tiktok_uploader.upload import upload_video

logging.basicConfig(level=logging.INFO)


def publish_tiktok(video_path: str, caption: str) -> dict:
    cookies_path = os.environ['TIKTOK_COOKIES_PATH']

    upload_video(
        filename=video_path,
        description=caption,
        cookies=cookies_path,
        headless=os.environ.get('PLAYWRIGHT_HEADLESS', 'true').lower() == 'true',
    )
    return {'status': 'published', 'platform': 'tiktok'}


if __name__ == '__main__':
    payload = json.loads(sys.stdin.read())
    result = publish_tiktok(payload['video_path'], payload['caption'])
    print(json.dumps(result))
```

**Limitações conhecidas:**
- Seletores da UI quebram quando o TikTok redesenha a interface (ocorre a cada 2-4 meses)
- Ao quebrar: atualizar a biblioteca (`pip install --upgrade tiktok-uploader`) é o primeiro passo
- Não publicar mais de ~10 vídeos/hora por conta
- Aumentar `slow_mo` se aparecer CAPTCHA

---

## 4. Upload para Instagram (Reels) — `playwright` direto

**Versão:** 1.58.0 (jan/2026) | Mantido pela Microsoft | ~12M downloads/semana

Não existe biblioteca dedicada ativa e confiável para Instagram. Script próprio com Playwright.

```bash
pip install playwright
playwright install chromium  # já instalado se usou tiktok-uploader
```

### Exportar sessão (uma única vez por conta)

```python
# workers/sessions/export_instagram_session.py
# Rodar UMA VEZ com headless=False para fazer login manualmente
import os
from playwright.sync_api import sync_playwright

with sync_playwright() as p:
    ctx = p.chromium.launch_persistent_context(
        user_data_dir=os.environ['INSTAGRAM_USER_DATA_DIR'],
        headless=False,
        viewport={'width': 1280, 'height': 900},
    )
    page = ctx.new_page()
    page.goto('https://www.instagram.com/accounts/login/')
    input('Faça login no browser aberto e pressione Enter aqui...')
    ctx.close()
    print('Perfil de browser salvo em', os.environ['INSTAGRAM_USER_DATA_DIR'])
```

### Upload

```python
# workers/publish_instagram.py
import json, os, sys, logging
from playwright.sync_api import sync_playwright

logging.basicConfig(level=logging.INFO)
log = logging.getLogger(__name__)


def publish_instagram(video_path: str, caption: str) -> dict:
    headless = os.environ.get('PLAYWRIGHT_HEADLESS', 'true').lower() == 'true'
    slow_mo = int(os.environ.get('PLAYWRIGHT_SLOW_MO_MS', '800'))

    with sync_playwright() as p:
        ctx = p.chromium.launch_persistent_context(
            user_data_dir=os.environ['INSTAGRAM_USER_DATA_DIR'],
            headless=headless,
            slow_mo=slow_mo,
            viewport={'width': 1280, 'height': 900},
        )
        page = ctx.new_page()

        log.info('Abrindo Instagram...')
        page.goto('https://www.instagram.com/', wait_until='networkidle')

        # Botão "Criar novo post" (ícone +)
        page.get_by_label('New post').click()

        # Selecionar Reel no menu
        page.get_by_role('menuitem', name='Reel').click()

        # Selecionar arquivo de vídeo
        log.info('Fazendo upload do arquivo...')
        with page.expect_file_chooser() as fc_info:
            page.get_by_role('button', name='Select from computer').click()
        file_chooser = fc_info.value
        file_chooser.set_files(video_path)

        # Aguardar processamento do vídeo
        log.info('Aguardando processamento...')
        page.wait_for_selector('video', timeout=90000)

        # Etapa Crop — avançar
        page.get_by_role('button', name='Next').click()
        page.wait_for_timeout(1500)

        # Etapa de efeitos/filtros — avançar
        page.get_by_role('button', name='Next').click()
        page.wait_for_timeout(1500)

        # Etapa de legenda
        caption_box = page.get_by_label('Write a caption...').or_(
            page.locator('div[contenteditable="true"]').last
        )
        caption_box.click()
        caption_box.fill(caption)

        # Publicar
        log.info('Publicando...')
        page.get_by_role('button', name='Share').click()

        # Aguardar confirmação
        page.wait_for_selector(
            'text=Your reel has been shared, text=Reel compartilhado',
            timeout=60000,
        )
        log.info('Publicado com sucesso!')
        ctx.close()

    return {'status': 'published', 'platform': 'instagram'}


if __name__ == '__main__':
    payload = json.loads(sys.stdin.read())
    result = publish_instagram(payload['video_path'], payload['caption'])
    print(json.dumps(result))
```

**Importante:** os seletores usam `get_by_role` e `get_by_label` (mais resilientes que CSS).
Quando o Instagram mudar a UI, esses são os primeiros a revisar.

---

## Bibliotecas descartadas

| Biblioteca | Motivo do descarte |
|-----------|-------------------|
| `instagrapi` | **Quebrada** desde fev/2026 — erros `unsupported_version` bloqueiam chamadas |
| `yt-dlp-wrap` (Node) | **Abandonada** desde set/2023 — sem atualizações há 2,5 anos |
| `ytdl-core` (Node) | Abandonada desde 2023 |
| `instagram-private-api` (Node) | Abandonada + ban agressivo |
| Selenium para TikTok | Mais detectável que Playwright — usar `tiktok-uploader` |

---

## Requisitos de ambiente

```bash
# Instalar todas as dependências Python dos workers
pip install yt-dlp tiktok-uploader playwright google-api-python-client \
            google-auth-oauthlib google-auth-httplib2

# Instalar browser (necessário para tiktok-uploader e playwright)
playwright install chromium

# FFmpeg no PATH (necessário para yt-dlp fazer merge de formatos)
# Windows: winget install Gyan.FFmpeg
# Linux:   apt install ffmpeg
```

## Versões mínimas

| Software | Versão mínima |
|----------|--------------|
| Python | 3.10 |
| yt-dlp | Sempre a última (atualizar mensalmente) |
| playwright | 1.50+ |
| FFmpeg | 6.0+ |
