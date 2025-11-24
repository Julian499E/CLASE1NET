public class Tortuga : Animal, Icaminar, Inadar
{
    public void Caminar()
    {
        Console.WriteLine($"{Nombre} esta caminando lentamente");
    }

    public void Nadar()
    {
        Console.WriteLine($"{Nombre} esta nadando despacio");
    }
}