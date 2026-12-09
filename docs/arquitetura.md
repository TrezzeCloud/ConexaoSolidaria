# Arquitetura inicial — Conexão Solidária

## Escopo da fundação

A solução contém dois processos implantáveis independentes:

1. **ConexaoSolidaria.Api**: identidade/JWT, usuários, campanhas, recepção de intenções de doação e consulta pública (a implementar).
2. **ConexaoSolidaria.Donations.Worker**: consumidor da fila, processamento de doações e atualização do total arrecadado (a implementar).

`ConexaoSolidaria.Contracts` é uma biblioteca compartilhada de contratos, **não um terceiro serviço**.

```mermaid
flowchart TD
  U[Doador ou GestorONG] --> API[ConexaoSolidaria.Api]
  API --> DB[(PostgreSQL)]
  API -. evento de doação, etapa futura .-> MQ[RabbitMQ]
  MQ -. consumo, etapa futura .-> WORKER[ConexaoSolidaria.Donations.Worker]
  WORKER -. totalização, etapa futura .-> DB
  G[Grafana] -. métricas a implementar .-> API
  G -. métricas a implementar .-> WORKER
```

## Requisito principal de mensageria

A API **não atualizará diretamente o total arrecadado**. O consumidor processará os eventos e só então realizará a atualização.

## Persistência

Nesta fundação foi escolhido **PostgreSQL**. As credenciais pertencem ao ambiente, não ao repositório. A lógica de persistência e as migrations ainda não foram implementadas.

## Observabilidade e Kubernetes

Manifests de Kubernetes, métricas, integração Grafana/Zabbix e dashboards serão implementados nas etapas posteriores. A existência de `/health` não substitui o requisito de dashboard real.
