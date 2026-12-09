namespace ConexaoSolidaria.Contracts.Events;

// Contrato reservado para a etapa de mensageria. Ainda não é publicado/consumido.
public sealed record DonationReceivedV1(
    Guid EventId,
    Guid DonationId,
    Guid CampaignId,
    Guid DonorId,
    decimal Amount,
    DateTimeOffset OccurredAt);
