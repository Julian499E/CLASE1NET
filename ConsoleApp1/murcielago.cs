public class Murcielago : Animal, Icaminar, Ivolar
{
    public void Caminar()
    {
        Console.WriteLine($"{Nombre} esta volando");
    }

    public void Volar()
    {
        Console.WriteLine($"{Nombre} esta nadando");
    }
}