using System;
using System.Collections.Generic;

namespace TableReservationAPI.NewModels;

public partial class Tabletype
{
    public int TypeId { get; set; }

    public string? TypeName { get; set; }

    public virtual ICollection<Table> Tables { get; set; } = new List<Table>();
}
