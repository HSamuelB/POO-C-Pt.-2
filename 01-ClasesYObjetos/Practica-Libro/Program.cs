var libro1 = new Libro("El principito", "Antoine");
var libro2 = new Libro("Hábitos Atómicos", "James Clear");

Console.WriteLine(libro1.Descripcion());
Console.WriteLine(libro2.Descripcion());
class Libro
{
    private string titulo;
    private string autor;
    private bool prestado;

    public Libro(string titulo, string autor)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.prestado = false;
    }

    public string Descripcion()
    {
        return titulo + " - " + autor;
    }
}