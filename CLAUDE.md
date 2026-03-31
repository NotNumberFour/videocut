# CLAUDE.md — Padrões do Projeto VideoCut

## Visão Geral

Sistema automatizado de pipeline multiplataforma para download, corte inteligente e publicação de vídeos no TikTok, Instagram e YouTube.

---

## Stack Tecnológica

| Camada | Tecnologia |
|---|---|
| Backend API | C# / .NET 8 — Clean Architecture |
| Workers | .NET Workers (um por estágio do pipeline) |
| Frontend | React + TypeScript + Vite |
| Banco de Dados | MySQL (via EF Core) || Mensageria | RabbitMQ |
| Armazenamento | Local disk ou S3-compatible |
| Download YouTube | Python (`yt-dlp`) + FFmpeg |
| IA / Transcrição | Python (Whisper ou serviço externo) |
| Upload TikTok | Python (`tiktok-uploader` v1.2.0) — Playwright-based |
| Upload Instagram | Python (`playwright` direto) — sem lib dedicada ativa |
| Upload YouTube | Python (`google-api-python-client`) — API oficial |

> **Nota:** Python é o idioma dos workers de mídia (download, transcrição, publicação via browser). C# cuida da orquestração, API e lógica de negócio.

---

## Estrutura de Projetos

```
videocut/
├── CLAUDE.md
├── docs/
│   ├── architecture.md          ← arquitetura geral
│   ├── libraries.md             ← levantamento de bibliotecas por plataforma
│   └── pipeline.md              ← fluxo detalhado do pipeline
├── src/
│   ├── Pipeline.Api/            ← HTTP endpoints (C#)
│   ├── Pipeline.Application/    ← casos de uso, DTOs, commands/queries
│   ├── Pipeline.Domain/         ← entidades, regras de negócio
│   ├── Pipeline.Infrastructure/ ← EF Core, PostgreSQL, RabbitMQ, storage
│   ├── Pipeline.Workers.*/      ← workers .NET por estágio
│   └── workers/                 ← scripts Python
│       ├── download.py          ← yt-dlp
│       ├── transcribe.py        ← Whisper
│       ├── publish_tiktok.py    ← Playwright
│       ├── publish_instagram.py ← Playwright
│       ├── publish_youtube.py   ← Google API
│       └── sessions/            ← exportação de sessão (rodar 1x manualmente)
└── frontend/
    └── src/
        ├── pages/
        ├── components/
        ├── services/
        └── hooks/
```

---

## Convenções de Código

### C# / .NET
- Clean Architecture obrigatória: `Domain → Application → Infrastructure → API`
- Nenhuma dependência de infraestrutura no `Domain` ou `Application`
- Usar `record` para DTOs, `class` para entidades de domínio
- Nomes em **inglês** no código; comentários e commits podem ser em **português**
- Async/await em todas as operações de I/O
- Sem `static` em serviços — usar injeção de dependência
- Exceções de domínio customizadas, nunca lançar `Exception` genérico

### Python
- Python 3.10+ obrigatório
- Um arquivo por worker/script; sem módulos gigantes
- Variáveis de ambiente para configs (nunca hardcode de credenciais)
- Usar `logging` padrão, não `print`
- Retornar JSON para stdout quando integrado com .NET via processo filho

### React / TypeScript
- TypeScript strict mode ativado
- Componentes funcionais com hooks — sem class components
- Nomear arquivos de componente em PascalCase: `VideoCard.tsx`
- Nomear hooks com prefixo `use`: `useVideoList.ts`
- Serviços de API em `services/api/` — nunca fazer fetch direto em componente

### Banco de Dados
- Todas as migrations via EF Core — nunca SQL manual em produção
- Nomes de tabelas em **snake_case** (ex: `video_fonte`, `corte_video`)
- Nunca deletar registros — usar soft delete com campo `deletado_em`
- UUID como chave primária em todas as tabelas

---

## Git

- Branch principal: `main`
- Feature branches: `feat/nome-da-feature`
- Bug fixes: `fix/descricao-do-bug`
- Commits em português, imperativo: `"Adiciona worker de download"`, `"Corrige timeout no upload TikTok"`
- PRs requerem descrição do que foi feito e como testar
- Não commitar: `.env`, secrets, binários, arquivos de vídeo

### .gitignore obrigatório incluir
```
*.env
*.mp4
*.mkv
*.avi
*.mov
*.wav
*.mp3
/bin/
/obj/
node_modules/
__pycache__/
*.pyc
.venv/
/data/sessions/       ← cookies e perfis de browser (NUNCA commitar)
playwright-report/
test-results/
```

---

## Variáveis de Ambiente

Todas as configurações sensíveis via `.env` (nunca no código):

```env
# YouTube (API oficial)
YOUTUBE_CLIENT_ID=
YOUTUBE_CLIENT_SECRET=

# TikTok (Playwright — cookies, não senha)
TIKTOK_COOKIES_PATH=/data/sessions/tiktok_cookies.json
TIKTOK_USER_DATA_DIR=/data/sessions/tiktok_profile

# Instagram (Playwright — cookies, não senha)
INSTAGRAM_COOKIES_PATH=/data/sessions/instagram_cookies.json
INSTAGRAM_USER_DATA_DIR=/data/sessions/instagram_profile

# Playwright
PLAYWRIGHT_HEADLESS=true
PLAYWRIGHT_SLOW_MO_MS=500   # atraso entre ações (ms) — aumentar se detectar bot

# Banco de dados
DATABASE_URL=postgresql://user:pass@localhost:5432/videocut

# RabbitMQ
RABBITMQ_URL=amqp://guest:guest@localhost:5672

# Storage
STORAGE_PATH=/data/videocut
```

### Gerenciamento de sessões Playwright

Cookies são exportados uma única vez após login manual e reutilizados nos workers:

```bash
# Exportar sessão do TikTok (rodar interativamente, uma vez)
python workers/sessions/export_tiktok_session.py

# Exportar sessão do Instagram (rodar interativamente, uma vez)
python workers/sessions/export_instagram_session.py
```

Os arquivos de sessão ficam em `/data/sessions/` e **nunca são commitados no git**.

---

## Workers Python — Regras

1. Cada worker é um script independente invocado via linha de comando
2. Recebe parâmetros via `sys.argv` ou JSON em stdin
3. Retorna resultado como JSON em stdout
4. Erros vão para stderr com código de saída != 0
5. O worker .NET responsável chama o script Python via `Process.Start()`

---

## APIs de Plataformas — Decisões

| Plataforma | Abordagem | Linguagem |
|---|---|---|
| YouTube Download | `yt-dlp` | Python |
| YouTube Upload | Google Data API v3 (oficial) | Python |
| TikTok Upload | Playwright — automação de browser | Python |
| Instagram Upload | Playwright — automação de browser | Python |

### Por que Playwright para TikTok e Instagram?

As APIs oficiais têm barreiras que inviabilizam uso imediato:
- **TikTok:** exige auditoria do app — todo conteúdo fica **privado** até aprovação (sem prazo)
- **Instagram:** exige conta **Business** vinculada a Página do Facebook + revisão de permissões pela Meta

Playwright automatiza o browser como um usuário humano faria, sem depender de aprovação de API.

### Regras para uso de Playwright em produção

1. **Sessão via cookies** — fazer login manual uma vez, exportar cookies, reutilizar no script
2. **Nunca hardcodar usuário/senha** — usar variáveis de ambiente; preferir cookies salvos
3. **Rodar em modo headless** — `headless=True` no worker, `headless=False` apenas para debug
4. **Um browser por conta** — não compartilhar contexto entre contas diferentes
5. **Delays humanizados** — usar `page.wait_for_timeout()` entre ações para não parecer bot
6. **Atualizar scripts** quando TikTok/Instagram mudar o layout (esperado a cada 2-4 meses)
7. **Usar perfis de browser persistentes** — evita re-login e reduz detecção

---

## Checklist antes de abrir PR

- [ ] Testes unitários passando
- [ ] Sem credenciais no código
- [ ] Migrations criadas (se alterou schema)
- [ ] `.env.example` atualizado (se adicionou variável nova)
- [ ] Logs adequados nos novos fluxos
- [ ] Worker idempotente (pode ser re-executado sem efeitos colaterais)
