using System;
using System.Collections.Generic;

namespace aplicacion1.Models;

public partial class Vehiculo
{
    public int Id { get; set; }

    public string Marca { get; set; } = null!;

    public string Modelo { get; set; } = null!;

    public int Age { get; set; }

    public decimal Price { get; set; }

    public string? Placa { get; set; }

    public string Estado { get; set; } = null!;
}
