using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Dish
{
    public int DishId { get; set; }

    public int? DishTypeId { get; set; }

    public int? DishPrice { get; set; }

    public string? DishPhoto { get; set; }

    public string? DishName { get; set; }

    public string? DishStatus { get; set; }

    public string? DishContent { get; set; }

    public string? DishDescription { get; set; }

    public virtual Dishtype? DishType { get; set; }

    public virtual ICollection<Ordercontent> Ordercontents { get; set; } = new List<Ordercontent>();
}
