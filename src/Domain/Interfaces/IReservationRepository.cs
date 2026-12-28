using SpaceReservationSystem.Domain.Entities;
using SpaceReservationSystem.Domain.Models;

namespace SpaceReservationSystem.Domain.Interfaces;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Reservation?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetActiveBySpaceAndDateAsync(Guid spaceId, DateTime date, CancellationToken ct = default);
    // Busca reservas próximas de un recurso
    //Task<IEnumerable<Reservation>> GetUpcomingByResourceAsync(Guid resourceId, DateTime fromDate, CancellationToken ct = default);
    // Busca reservas próximas de un espacio
    //Task<IEnumerable<Reservation>> GetUpcomingBySpaceAsync( Guid spaceId, DateTime fromDate, CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetByCareerAsync(Guid careerId, CancellationToken ct = default);
    // Busca reservas de un recurso para una fecha
    Task<IEnumerable<Reservation>> GetActiveByResourceAndDateAsync(Guid resourceId, DateTime date, CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetCreatedForOthersAsync(Guid creatorId, CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetAllExcludingDraftAsync(CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetForVicerrectorReviewAsync(CancellationToken ct = default);
    Task<IEnumerable<Reservation>> GetForAssetsReviewAsync(CancellationToken ct = default);
    Task<List<ReservationActivityRow>> GetActivityByUserAsync(Guid userId, int limit, CancellationToken ct = default);
    Task<List<ReservationMineStats>> GetMineStatsAsync(Guid userId, CancellationToken ct = default);
    void RemoveResource(ReservationResource resource);
    void AddResource(ReservationResource resource);
    void Add(Reservation reservation);
    void Update(Reservation reservation);
    void AddHistory(ReservationHistory history);
    void Remove(Reservation reservation);
}