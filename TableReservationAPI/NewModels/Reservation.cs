using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Reservation
{
    public int ReservationId { get; set; }

    public int? ReservationTableId { get; set; }

    public int? ReservationUserId { get; set; }

    public int? ReservationPersons { get; set; }

    public TimeOnly? ReservationStartTime { get; set; }

    public DateOnly? ReservationDate { get; set; }

    public TimeOnly? ReservatoinEndTime { get; set; }

    public string? ReservationStatus { get; set; }

    public string? ReservationUserPhone { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Table? ReservationTable { get; set; }

    public virtual User? ReservationUser { get; set; }
}
