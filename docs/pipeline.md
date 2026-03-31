# Fluxo Detalhado do Pipeline

## Estados de um Vídeo

```
DETECTADO → BAIXANDO → BAIXADO → TRANSCREVENDO → TRANSCRITO
    → ANALISANDO → ANALISADO → RENDERIZANDO → RENDERIZADO
    → GERANDO_METADADOS → METADADOS_PRONTOS → GERANDO_THUMBNAIL
    → PRONTO_PARA_PUBLICAR → PUBLICANDO → PUBLICADO | ERRO
```

---

## Configurações por Plataforma

### TikTok
| Parâmetro | Valor |
|-----------|-------|
| Formato | Vertical 9:16 |
| Resolução | 1080×1920 |
| Duração máxima | 10 minutos (até 60 min para contas verificadas) |
| Duração ideal | 15s – 60s |
| Legenda | Obrigatória |
| Hashtags | No campo `title` da API (não na legenda separada) |

### Instagram Reels
| Parâmetro | Valor |
|-----------|-------|
| Formato | Vertical 9:16 |
| Resolução | 1080×1920 |
| Duração máxima | 90 segundos |
| Duração ideal | 15s – 60s |
| Legenda | Campo `caption` da Graph API |
| Thumbnail | Não suportado via API (plataforma escolhe frame automático) |

### YouTube Shorts
| Parâmetro | Valor |
|-----------|-------|
| Formato | Vertical 9:16 |
| Resolução | 1080×1920 |
| Duração máxima | 60 segundos |
| Identificação | `#Shorts` no título ou descrição |

### YouTube (vídeo completo ou recorte longo)
| Parâmetro | Valor |
|-----------|-------|
| Formato | Horizontal 16:9 |
| Resolução | 1920×1080 (mínimo 1280×720) |
| Thumbnail | JPEG, mínimo 2MB, 1280×720 |
| Categorias | ID 22 = People & Blogs, 24 = Entertainment, 28 = Science & Technology |

---

## Layouts Visuais

Cada plataforma tem um layout configurável com:

- **Posição da legenda:** topo, meio ou rodapé
- **Fonte e tamanho** da legenda
- **Cor de fundo** da caixa de legenda
- **Posição e tamanho** do logo
- **Cor de borda/moldura** do vídeo
- **Imagem de background** (para conteúdo de áudio)

Layouts são armazenados no banco (`layout_plataforma`) e aplicados no worker de render via FFmpeg.

### Exemplo de filtro FFmpeg para legenda
```bash
ffmpeg -i input.mp4 \
  -vf "scale=1080:1920:force_original_aspect_ratio=decrease,\
       pad=1080:1920:(ow-iw)/2:(oh-ih)/2:black,\
       subtitles=legenda.srt:force_style='FontSize=24,PrimaryColour=&HFFFFFF,\
       BackColour=&H80000000,BorderStyle=4'" \
  -c:v libx264 -preset fast -crf 23 \
  -c:a aac -b:a 128k \
  output.mp4
```

---

## Templates de Thumbnail

Campos configuráveis por template:
- Imagem de fundo (upload via API)
- Logo (posição X/Y, tamanho)
- Texto principal (fonte, cor, tamanho, posição)
- Texto secundário (subtítulo)
- Overlay de cor semitransparente

O worker de thumbnail usa os dados da transcrição para sugerir o texto principal (pico de audiência, momento mais relevante).

---

## Retry e Tratamento de Erros

### Estratégia de retry
- Máximo 3 tentativas por mensagem
- Backoff exponencial: 1min → 5min → 15min
- Após 3 falhas: mover para fila de erros (`queue.dead-letter`)
- Alertar via log estruturado (Serilog/ElasticSearch)

### Erros por estágio
| Estágio | Erros comuns | Ação |
|---------|-------------|------|
| Download | Vídeo privado/removido, quota yt-dlp | Retry 3x, então marcar como erro |
| Transcrição | Timeout, áudio ruim | Retry com qualidade menor |
| Render | FFmpeg crash, disco cheio | Alertar imediatamente |
| Upload YouTube | Quota excedida (10k units) | Agendar para o dia seguinte |
| Upload TikTok | App não auditado | Publicar como privado até auditoria |
| Upload Instagram | Container não processado | Polling por até 5 minutos |

---

## Configuração de Canais Monitorados

Campos de um canal monitorado:
```json
{
  "canal_id": "UCxxxxxxxxxxxx",
  "nome": "Nome do Canal",
  "ativo": true,
  "intervalo_verificacao_minutos": 60,
  "plataformas_destino": ["tiktok", "instagram", "youtube"],
  "filtro_duracao_minima_segundos": 300,
  "filtro_duracao_maxima_segundos": 7200,
  "idioma": "pt-BR",
  "conta_publicacao_tiktok_id": "uuid",
  "conta_publicacao_instagram_id": "uuid",
  "conta_publicacao_youtube_id": "uuid",
  "layout_tiktok_id": "uuid",
  "layout_instagram_id": "uuid",
  "template_thumbnail_id": "uuid"
}
```

---

## Ambiente de Desenvolvimento

### Novos workers implementados
- `workers/transcribe.py` — transcrição Whisper local
- `workers/analysis_cortes_ollama.py` — análise de cortes via Ollama
- `workers/render.py` — recorte e render FFmpeg para cada plataforma

### Exemplo de execução passo a passo (sem RabbitMQ)
```bash
# 1) Baixar vídeo
python workers/download.py <<'EOF'
{"url":"https://www.youtube.com/watch?v=VIDEO_ID","output_dir":"./tmp","video_id":"VIDEO_ID"}
EOF

# 2) Transcrever áudio/vídeo
python workers/transcribe.py <<'EOF'
{"audio_path":"./tmp/VIDEO_ID.mp4","output_dir":"./tmp/transcript","language":"pt","model":"small"}
EOF

# 3) Analisar cortes com Ollama
python workers/analysis_cortes_ollama.py <<'EOF'
{
  "video_id":"VIDEO_ID",
  "title":"Teste",
  "duration":180,
  "segments": [{"start":0.0,"end":5.0,"text":"ola mundo"}],
  "platforms":["tiktok","instagram","youtube"]
}
EOF

# 4) Renderizar recortes
python workers/render.py <<'EOF'
{
  "video_path":"./tmp/VIDEO_ID.mp4",
  "cuts":[{"id":"cut1","platform":"tiktok","start":0,"end":45,"caption":"Teste"}],
  "output_dir":"./tmp/render"
}
EOF
```

### Requisitos mínimos
- Docker (MySQL + RabbitMQ via docker-compose)
- .NET 8 SDK
- Python 3.10+
- FFmpeg no PATH
- yt-dlp no PATH (ou instalar via pip)
- Node.js 20+ (para o frontend)

### Subir ambiente local
```bash
docker-compose up -d  # MySQL + RabbitMQ

# Backend
cd src/Pipeline.Api
dotnet run

# Frontend
cd frontend
npm install
npm run dev

# Worker de teste (Python)
python workers/download.py --url "https://youtube.com/watch?v=VIDEO_ID"
```
