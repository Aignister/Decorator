public class SilencedBehavior : IWeaponBehavior
{
    public void Disparar(string nombre, int dano, int precision)
        => Console.WriteLine($"Disparo silenciado de: {nombre}, con daño de: {dano}, y precision de: {precision}");

    public void Inspeccionar(string descripcion)
        => Console.WriteLine($"Inspeccion de: {descripcion} silenciada");

    public void Recargar(string nombre)
        => Console.WriteLine($"Recargando: {nombre} silenciada");
}