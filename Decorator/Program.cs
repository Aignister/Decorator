internal class Program
{
    private static void Main(string[] args)
    {
        WeaponComponent arma = new WeaponUSP();

        arma = new AttSilencer(arma);
        arma = new AttHandle(arma);
        arma = new AttExtendedMag(arma);

        Console.WriteLine("Estadisticas");
        Console.WriteLine($"Nombre: {arma.Nombre}");
        Console.WriteLine($"Daño: {arma.Dano}");
        Console.WriteLine($"Precision: {arma.Precision}");
        Console.WriteLine($"Precio: {arma.Precio}");
        Console.WriteLine($"Descripcion: {arma.Descripcion}");

        Console.WriteLine();
        Console.WriteLine("Acciones");
        arma.Disparar();
        arma.Inspeccionar();
        arma.Recargar();

        Console.ReadKey();
    }
}