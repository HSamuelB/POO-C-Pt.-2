var gato = new Mascota("Isabella", 2);
gato.Presentarse();

class Mascota (string nombre, int edad)
{
    public void Presentarse()
    {
        Console.WriteLine($"Me llamo {nombre} y tengo {edad} años");
    }
}