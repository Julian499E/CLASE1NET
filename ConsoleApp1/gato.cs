public class Gato : Animal, Icaminar
{
    public void Caminar()
    {
        Console.WriteLine($"{Nombre} caminando sigilosamente");
    }
}