using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Order
{
    public int OrderId { get; set; }

    public int? OrderReservationId { get; set; }

    public virtual Reservation? OrderReservation { get; set; }

    public virtual ICollection<Ordercontent> Ordercontents { get; set; } = new List<Ordercontent>();
}
