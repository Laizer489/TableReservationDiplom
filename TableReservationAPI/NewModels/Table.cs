using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Table
{
    public int TableId { get; set; }

    public int? TableCapacity { get; set; }

    public int? TableTypeId { get; set; }

    public string? TablePlace { get; set; }

    public string? TableStatus { get; set; }

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual Tabletype? TableType { get; set; }
}
