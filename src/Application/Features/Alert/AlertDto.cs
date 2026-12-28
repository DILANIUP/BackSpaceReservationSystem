using SpaceReservationSystem.Domain.Enums;

namespace SpaceReservationSystem.Application.Features.Alert;

// Datos que llegan al crear una alerta
public record CreateAlertRequest(
    AlertType Type,
    string Description,
    Guid? ResourceId,   
    Guid? SpaceId       
);

// Datos que se devuelven una alerta
public record AlertResponse(
    Guid Id,
    AlertType Type,
    string Description,
    DateTime CreatedAt,
    Guid? CreatedBy,
    string? CreatedByName,
    DateTime? ResolvedAt,  // null mientras no se resuelva
    bool IsResolved,
    string? ResolutionObservation,
    Guid? ResourceId,
    Guid? SpaceId
);

public record ResolveAlertRequest(
    string Observation
);

// Reserva del usuario con lo que se puede reportar en ella
public record AlertReservationResponse(
    Guid ReservationId,
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    AlertTargetResponse? Space,
    List<AlertTargetResponse> Resources
);

public record AlertTargetResponse(
    Guid Id,
    string Name
);
