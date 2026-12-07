IDescontable camiseta = new Camiseta(50000m);

Console.WriteLine(camiseta.PrecioConDescuento(20));

interface IDescontable
{
    decimal Precio { get; }

    decimal PrecioConDescuento(decimal pct)
    {
        return Precio - Precio * pct / 100;
    }
}

class Camiseta(decimal precio) : IDescontable
{
    public decimal Precio { get; } = precio;
}