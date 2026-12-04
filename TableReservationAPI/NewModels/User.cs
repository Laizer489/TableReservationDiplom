using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class User
{
    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string? UserSurname { get; set; }

    public string? UserPatronomic { get; set; }

    public string? UserPhone { get; set; }

    public string? UserMail { get; set; }

    public string? UserPassword { get; set; }

    public int? UserRoleId { get; set; }

    public string? UserStatus { get; set; }

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual Role? UserRole { get; set; }
}
