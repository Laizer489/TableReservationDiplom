using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Ordercontent
{
    public int ContentId { get; set; }

    public int? ContentDishId { get; set; }

    public int? ContentOrderId { get; set; }

    public virtual Dish? ContentDish { get; set; }

    public virtual Order? ContentOrder { get; set; }
}
