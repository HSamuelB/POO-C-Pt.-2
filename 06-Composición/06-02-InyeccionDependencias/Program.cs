ILogger logger = new ConsoleLogger();

Servicio servicio = new Servicio(logger);

servicio.Ejecutar();

interface ILogger
{
    void Log(string mensaje);
}

class ConsoleLogger : ILogger
{
    public void Log(string mensaje)
    {
        Console.WriteLine($"LOG: {mensaje}");
    }
}

class Servicio(ILogger logger)
{
    public void Ejecutar()
    {
        logger.Log("Ejecutando");
    }
}