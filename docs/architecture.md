# Arquitetura do Pipeline Multiplataforma

## Visão Geral

Sistema que monitora canais do YouTube, baixa vídeos, transcreve, corta inteligentemente para diferentes plataformas e publica automaticamente com metadados e thumbnails gerados por IA.

```
YouTube → Download → Transcrição → Análise IA → Corte/Render → Metadados → Thumbnail → Publicação
```

---

## Diagrama de Fluxo

```
┌─────────────────────────────────────────────────────────────────┐
│                        Pipeline.Api (C#)                        │
│              Configuração · Preview · Histórico                 │
└──────────────────────────┬──────────────────────────────────────┘
                           │ REST
┌──────────────────────────▼──────────────────────────────────────┐
│                      RabbitMQ (Filas)                           │
└─┬────────┬────────┬────────┬────────┬────────┬────────┬────────┘
  │        │        │        │        │        │        │
  ▼        ▼        ▼        ▼        ▼        ▼        ▼
Monitor  Download  Transc.  AnáliseIA  Render  Metad.  Publish
(C#)   (C#+Python)(Python)  (Python)  (C#)   (C#+AI) (C# x3)
```

---

## Estágios do Pipeline

### 1. Monitor YouTube
- **Worker:** `Pipeline.Workers.MonitorYoutube` (C#)
- **Função:** Verifica canais cadastrados via YouTube Data API, detecta novos vídeos
- **Fila saída:** `queue.video.download`

### 2. Download de Vídeo
- **Worker:** `Pipeline.Workers.DownloadVideo` (C# + Python)
- **Script Python:** `workers/download.py` — usa `yt-dlp`
- **Saídas:** arquivo de vídeo + áudio separado
- **Fila saída:** `queue.audio.transcription`

### 3. Transcrição
- **Worker:** `Pipeline.Workers.Transcricao` (C# chama Python)
- **Script Python:** `workers/transcribe.py` — usa Whisper ou API externa
- **Saída:** JSON com segmentos de texto + timestamps
- **Fila saída:** `queue.video.cut.analysis`

### 4. Análise de Cortes (IA)
- **Worker:** `Pipeline.Workers.AnaliseCortesIA` (Python ou C# + LLM)
- **Função:** Identifica os melhores momentos para cada plataforma
- **Saída:** Lista de cortes com início/fim e plataforma alvo
- **Fila saída:** `queue.video.render`

### 5. Render de Vídeo
- **Worker:** `Pipeline.Workers.RenderVideo` (C# + FFmpeg)
- **Função:** Corta o vídeo, aplica layout visual, adiciona legendas
- **Saída:** Arquivos de vídeo prontos por plataforma
- **Fila saída:** `queue.video.metadata`

### 6. Metadados (IA)
- **Worker:** `Pipeline.Workers.MetadadosIA` (C# + LLM)
- **Função:** Gera título, descrição, hashtags para cada plataforma
- **Fila saída:** `queue.video.thumbnail`

### 7. Thumbnail
- **Worker:** `Pipeline.Workers.Thumbnail` (C#)
- **Função:** Gera thumbnail a partir de template configurável
- **Fila saída:** `queue.publish.*`

### 8. Publicação
- **Workers:** `PublishTikTok`, `PublishInstagram`, `PublishYoutube` (C#)
- **Filas:** `queue.publish.tiktok`, `queue.publish.instagram`, `queue.publish.youtube`
- **Fila saída:** `queue.status.update`

### 9. Status
- **Worker:** `Pipeline.Workers.Status` (C#)
- **Função:** Registra resultado, atualiza banco, notifica

---

## Filas RabbitMQ

| Fila | Produtor | Consumidor |
|------|----------|------------|
| `queue.youtube.monitor` | Monitor (timer) | Monitor |
| `queue.video.download` | Monitor | DownloadVideo |
| `queue.audio.transcription` | DownloadVideo | Transcricao |
| `queue.video.cut.analysis` | Transcricao | AnaliseCortesIA |
| `queue.video.render` | AnaliseCortesIA | RenderVideo |
| `queue.video.metadata` | RenderVideo | MetadadosIA |
| `queue.video.thumbnail` | MetadadosIA | Thumbnail |
| `queue.publish.tiktok` | Thumbnail | PublishTikTok |
| `queue.publish.instagram` | Thumbnail | PublishInstagram |
| `queue.publish.youtube` | Thumbnail | PublishYoutube |
| `queue.status.update` | Publishers | Status |
| `queue.retry` | Qualquer worker com erro | Worker original |

---

## Banco de Dados (MySQL)

### Entidades Principais

```sql
video_fonte          -- Vídeos originais do YouTube
transcricao          -- Segmentos de transcrição com timestamps
corte_video          -- Cortes gerados por plataforma
metadata_corte       -- Título, descrição, hashtags do corte
thumbnail_corte      -- Thumbnail gerada
publicacao           -- Resultado da publicação em cada plataforma
canal_monitorado     -- Canais do YouTube monitorados
plataforma_config    -- Configurações por plataforma (formato, duração, etc.)
layout_plataforma    -- Layout visual (posição de legenda, logo, etc.)
template_thumbnail   -- Templates de thumbnail
conta_publicacao     -- Credenciais/tokens por conta e plataforma
asset                -- Arquivos auxiliares (logos, backgrounds, fontes)
```

### Campos padrão em todas as tabelas

```sql
id              UUID PRIMARY KEY DEFAULT gen_random_uuid()
criado_em       TIMESTAMPTZ NOT NULL DEFAULT NOW()
atualizado_em   TIMESTAMPTZ NOT NULL DEFAULT NOW()
deletado_em     TIMESTAMPTZ NULL  -- soft delete
```

---

## API REST (Pipeline.Api)

### Canais
```
GET    /api/canais
POST   /api/canais
PUT    /api/canais/{id}
PATCH  /api/canais/{id}/ativar
PATCH  /api/canais/{id}/desativar
```

### Plataformas
```
GET    /api/plataformas
PUT    /api/plataformas/{id}
```

### Layouts
```
GET    /api/layouts
POST   /api/layouts
PUT    /api/layouts/{id}
POST   /api/layouts/{id}/upload-logo
```

### Thumbnails
```
GET    /api/thumbnails/templates
POST   /api/thumbnails/templates
PUT    /api/thumbnails/templates/{id}
POST   /api/thumbnails/templates/{id}/upload-background
```

### Contas de Publicação
```
GET    /api/contas-publicacao
POST   /api/contas-publicacao
PUT    /api/contas-publicacao/{id}
DELETE /api/contas-publicacao/{id}
```

### Preview
```
POST   /api/preview/layout
POST   /api/preview/thumbnail
POST   /api/preview/legenda
```

### Histórico & Reprocessamento
```
GET    /api/videos
GET    /api/videos/{id}
GET    /api/publicacoes
GET    /api/publicacoes/{id}
POST   /api/reprocessar/{corte_id}
```

---

## Princípios Arquiteturais

1. **Separação total:** API, frontend e workers são projetos independentes
2. **Domínio limpo:** regras de negócio não dependem de HTTP, banco ou fila
3. **Configurabilidade:** nenhuma config visual ou operacional está hardcoded
4. **Idempotência:** workers podem ser re-executados sem efeitos colaterais
5. **Resiliência:** falhas têm retry automático, log estruturado e reprocessamento manual
6. **Auditoria:** toda publicação é registrada com status, timestamp e resposta da plataforma
