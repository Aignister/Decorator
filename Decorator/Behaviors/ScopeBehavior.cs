public class ScopeBehavior : IWeaponBehavior
{
    public void Disparar(string nombre, int dano, int precision)
        => Console.WriteLine($"Disparo apuntando con: {nombre}, con daño de: {dano}, y precision de: {precision}");

    public void Inspeccionar(string descripcion)
        => Console.WriteLine($"Inspeccion de: {descripcion} con mira");

    public void Recargar(string nombre)
        => Console.WriteLine($"Recargando: {nombre}");
}