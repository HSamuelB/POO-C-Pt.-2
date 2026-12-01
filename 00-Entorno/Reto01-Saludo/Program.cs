var saludo = new Saludo();

Console.WriteLine(saludo.Decir("Ana"));

class Saludo
{
    public string Decir(string nombre)
    {
        return "Hola, " + nombre;
    }
}