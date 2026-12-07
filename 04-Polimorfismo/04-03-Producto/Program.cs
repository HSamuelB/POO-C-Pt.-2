Producto producto = new Producto("Café", 4500m);

Console.WriteLine(producto);

class Producto(string nombre, decimal precio)
{
    public string Nombre { get; } = nombre;

    public decimal Precio { get; } = precio;

    public override string ToString()
    {
        return $"{Nombre} - {Precio}";
    }
}