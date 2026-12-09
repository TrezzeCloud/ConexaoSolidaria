# Conexão Solidária — Hackathon FIAP (11NETT)

Projeto acadêmico novo para a ONG fictícia **Esperança Solidária**, com API de campanhas/doadores e processamento assíncrono de doações.

> **Estado atual: Etapa 1 (fundação técnica).** Esta estrutura é um scaffold: cadastro, JWT, campanhas, doações, conexão com RabbitMQ, acesso ao PostgreSQL, Kubernetes, dashboard Grafana e validações de negócio **ainda não estão implementados**.

## Arquitetura

| Aplicação | Papel | Porta local |
| --- | --- | --- |
| `ConexaoSolidaria.Api` | API pública e regras de negócio (a implementar) | `5080` |
| `ConexaoSolidaria.Donations.Worker` | Host do consumidor de eventos (a implementar) | `5081` |
| `ConexaoSolidaria.Contracts` | Biblioteca de contratos comuns; não é um microsserviço | — |

Infraestrutura inicial: PostgreSQL e RabbitMQ. Veja [docs/arquitetura.md](docs/arquitetura.md).

## Pré-requisitos

- .NET SDK 10
- Docker Desktop com Docker Compose v2
- Git

## Executar localmente com .NET

Na raiz do repositório:

```powershell
dotnet restore ConexaoSolidaria.slnx
dotnet build ConexaoSolidaria.slnx
dotnet run --project src/ConexaoSolidaria.Api --urls http://localhost:5080
```

Em outro terminal:

```powershell
dotnet run --project src/ConexaoSolidaria.Donations.Worker --urls http://localhost:5081
```

Conferir `http://localhost:5080/health` e `http://localhost:5081/health`.

## Executar via Docker Compose

Crie `.env` a partir de `.env.example` e **substitua as senhas locais**:

```powershell
Copy-Item .env.example .env
docker compose up --build -d
docker compose ps
```

- API: http://localhost:5080/health
- Worker: http://localhost:5081/health
- RabbitMQ Management: http://localhost:15672 (usuário/senha do `.env`)
- PostgreSQL: `localhost:5433` (usuário/senha do `.env`)

O Compose inicia o broker e o banco, mas **as aplicações ainda não os utilizam**; essa integração será construída nas próximas etapas.

Para encerrar:

```powershell
docker compose down
```

## CI/CD

O workflow `.github/workflows/ci.yml`, executado em push/PR para `main`, restaura, compila e constrói duas imagens Docker. **Ainda não publica as imagens nem realiza deploy no Kubernetes**, que é opcional no enunciado. Testes e métricas reais serão acrescentados nas próximas etapas.

## Etapas seguintes

1. Cadastro público de doadores, JWT com `GestorONG` e `Doador`, hash de senha e validação de CPF.
2. Gestão de campanhas e painel público de transparência.
3. Doações via RabbitMQ, consumer e totalização processada pelo Worker.
4. Manifests Kubernetes (Deployments, Services, ConfigMaps) e execução em cluster local.
5. Métricas reais e Grafana; avaliação de Zabbix conforme critérios do curso.
6. Documentação final, justificativa do(s) banco(s), evidências e vídeo de até 15 minutos.

## Fonte de requisitos

`HACKATHON 11NETT.pdf`, da Pós-Tech FIAP. O documento original deve ser mantido como fonte de referência no projeto da disciplina, mas não precisa ser redistribuído neste repositório.
