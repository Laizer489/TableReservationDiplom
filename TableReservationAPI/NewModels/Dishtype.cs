using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Dishtype
{
    public int TypeId { get; set; }

    public string? TypeName { get; set; }

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
