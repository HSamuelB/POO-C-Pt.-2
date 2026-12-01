var m = new Mascota("Misu");
m.Saludar();


class Mascota(string nombre)
{
    public void Saludar() =>
        Console.WriteLine($"Miau, soy {nombre}");
}