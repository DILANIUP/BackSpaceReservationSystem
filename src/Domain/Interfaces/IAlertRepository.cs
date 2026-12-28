using SpaceReservationSystem.Domain.Entities;

namespace SpaceReservationSystem.Domain.Interfaces;

public interface IAlertRepository
{
    Task<Alert?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<List<Alert>> GetByCreatedByAsync(
        Guid userId,
        CancellationToken ct = default);

    Task<List<Alert>> GetPendingAsync(
        CancellationToken ct = default);

    Task<List<Alert>> GetAllAsync(
        CancellationToken ct = default);

    // Reservas aprobadas del usuario, con su espacio y recursos
    Task<List<Reservation>> GetApprovedReservationsAsync(
        Guid userId,
        CancellationToken ct = default);

    void Add(Alert alert);

    void Update(Alert alert);
}