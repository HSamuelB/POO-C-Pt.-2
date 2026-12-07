Console.WriteLine(Describir(42));
Console.WriteLine(Describir("hola"));
Console.WriteLine(Describir(null));
Console.WriteLine(Describir(true));

static string Describir(object? o) => o switch
{
    int n    => $"entero {n}",
    string s => $"texto {s}",
    null     => "nada",
    _        => "otro"
};