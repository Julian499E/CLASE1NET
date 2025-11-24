public class Caballo : Animal, Icaminar
{
    public void Caminar()
    {
        Console.WriteLine($"{Nombre} esta galopando");
    }
}