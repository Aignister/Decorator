public interface IWeaponBehavior
{
    void Disparar(string nombreArma, int dano, int precision);
    void Inspeccionar(string descripcion);
    void Recargar(string nombreArma);
}