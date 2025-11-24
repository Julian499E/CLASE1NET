class Program
{
    static void Main(string[] args)
    {
        Perro perro = new Perro() { Nombre = "Max"};
        perro.Caminar();
        Gato gato = new Gato() { Nombre = "Michin"};
        gato.Caminar();
        Pajaro pajaro = new Pajaro() { Nombre = "Piolin"};
        pajaro.Volar();
        Pez pez = new Pez  () { Nombre = "Nemo"};
        pez.Nadar();
        Caballo caballo = new Caballo() {Nombre = "Spirit"};
        caballo.Caminar();
        Serpiente serpiente = new Serpiente() { Nombre = "Kaa"};
        serpiente.arrastrarse();
        Tortuga tortuga = new Tortuga() { Nombre = "Rocky"};
        tortuga.Caminar();
        tortuga.Nadar();
        Murcielago murcielago = new Murcielago() { Nombre = "Dracula"};
        murcielago.Caminar();
        murcielago.Volar(); 
    }
}