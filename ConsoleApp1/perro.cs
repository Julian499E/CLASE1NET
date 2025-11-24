public class Perro : Animal, Icaminar
{
    public void Caminar()
    {
        Console.WriteLine($"{Nombre} esta caminando");
    }
}