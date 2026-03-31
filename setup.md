# Como rodar o VideoCut localmente

## Pré-requisitos

- Docker Desktop rodando
- .NET 10 SDK
- Python 3.10+
- Node.js 20+
- FFmpeg no PATH (`winget install Gyan.FFmpeg`)

## 1. Banco de dados e RabbitMQ

```bash
# Na raiz do projeto
docker-compose up -d
```

## 2. Instalar dependências Python

```bash
cd workers
pip install -r requirements.txt
playwright install chromium
```

## 3. Iniciar a API (C#)

```bash
cd src/Pipeline.Api
dotnet run
# API disponível em http://localhost:5000
# Swagger em http://localhost:5000/swagger
```

A API roda a migration automaticamente na inicialização.

## 4. Iniciar o Frontend (React)

```bash
cd frontend
npm install
npm run dev
# Frontend em http://localhost:5173
```

## 5. Usar o sistema

1. Abra `http://localhost:5173` no browser
2. Clique em **Criar Conta** e registre-se
3. Vá em **Contas Sociais**
4. Clique **Conectar TikTok** → Chromium abre na tela → faça login → aguarde "✓ Conectado"
5. Repita para Instagram e YouTube
6. Vá em **Canais** → adicione um canal do YouTube pelo ID (ex: `UCxxxxxx`)

## Variáveis de ambiente (.env)

Edite o `.env` na raiz do projeto conforme necessário.
O `WORKERS_PATH` deve apontar para a pasta `workers/` do projeto.
