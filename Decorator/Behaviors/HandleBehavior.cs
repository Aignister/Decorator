public class HandleBehavior : IWeaponBehavior
{
    public void Disparar(string nombre, int dano, int precision)
        => Console.WriteLine($"Disparo de: {nombre}, con daño de: {dano} y precision de: {precision}");

    public void Inspeccionar(string descripcion)
        => Console.WriteLine($"Inspeccion de: {descripcion} con empuñadura");

    public void Recargar(string nombre)
        => Console.WriteLine($"Recargando: {nombre}");
}