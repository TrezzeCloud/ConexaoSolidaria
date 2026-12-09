# ADR-001: Escopo mínimo do Hackathon

**Status:** Aceita

## Contexto

O documento *HACKATHON 11NETT.pdf* exige pelo menos dois microsserviços, RabbitMQ ou Kafka, Kubernetes local, métricas reais no Grafana e build Docker por CI.

## Decisão

- Um repositório público (monorepo) e dois processos independentes (API e Worker).
- .NET 10 e ASP.NET Core.
- PostgreSQL como banco inicial, com justificativa a ser formalizada no relatório de entrega.
- RabbitMQ para mensagens na etapa de negócio.
- GitHub Actions com build .NET e geração de duas imagens Docker.
- Kubernetes e observabilidade serão adicionados antes da entrega.

## Fora do escopo inicial

API Gateway, MongoDB, múltiplos repositórios, frontend, pagamento real e transações distribuídas avançadas não são requisitos obrigatórios do enunciado e não serão criados nesta fundação.
