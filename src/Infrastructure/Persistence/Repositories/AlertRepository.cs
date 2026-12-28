using Microsoft.EntityFrameworkCore;
using SpaceReservationSystem.Domain.Entities;
using SpaceReservationSystem.Domain.Enums;
using SpaceReservationSystem.Domain.Interfaces;
using SpaceReservationSystem.Infrastructure.Data;

namespace SpaceReservationSystem.Infrastructure.Persistence.Repositories;

public class AlertRepository : IAlertRepository
{
    private readonly AppDbContext _context;

    public AlertRepository(AppDbContext context) => _context = context;

    public async Task<Alert?> GetByIdAsync(
        Guid id,
        CancellationToken ct = default)
        => await _context.Alerts
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<List<Alert>> GetByCreatedByAsync(
        Guid userId,
        CancellationToken ct = default)
        => await _context.Alerts
            .Where(a => a.CreatedBy == userId)
            .ToListAsync(ct);

    public async Task<List<Alert>> GetPendingAsync(
        CancellationToken ct = default)
        => await _context.Alerts
            .Where(a => !a.IsResolved)
            .ToListAsync(ct);

    public async Task<List<Alert>> GetAllAsync(
        CancellationToken ct = default)
        => await _context.Alerts
            .ToListAsync(ct);

    public async Task<List<Reservation>> GetApprovedReservationsAsync(
        Guid userId,
        CancellationToken ct = default)
        => await _context.Reservations
            .AsNoTracking()
            .Include(r => r.Space)
            .Include(r => r.ReservationResources)
                .ThenInclude(rr => rr.Resource)
            .Where(r => r.UserId == userId && r.CurrentStatus == ReservationStatus.Approved)
            .OrderByDescending(r => r.Slot.Date)
            .ThenByDescending(r => r.Slot.StartTime)
            .ToListAsync(ct);

    public void Add(Alert alert) => _context.Alerts.Add(alert);

    public void Update(Alert alert) => _context.Alerts.Update(alert);
}