public class ExtendedMagBehavior : IWeaponBehavior
{
    public void Disparar(string nombre, int dano, int precision)
        => Console.WriteLine($"Disparo con: {nombre}, con daño de: {dano}, y precision de: {precision}");

    public void Inspeccionar(string descripcion)
        => Console.WriteLine($"Inspeccion de: {descripcion} con cargador extendido");

    public void Recargar(string nombre)
        => Console.WriteLine($"Recargando: {nombre} con cargador extendido");
}