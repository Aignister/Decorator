public abstract class WeaponComponent
{

    protected IWeaponBehavior _behavior;

    public void SetBehavior(IWeaponBehavior behavior)
    {
        _behavior = behavior;
    }

    public abstract string Nombre { get; }
    public abstract int Dano { get; }
    public abstract int Precision { get; }
    public abstract int Precio { get; }
    public abstract string Descripcion { get; }

    public virtual void Disparar() => _behavior.Disparar(Nombre, Dano, Precision);
    public virtual void Inspeccionar() => _behavior.Inspeccionar(Descripcion);
    public virtual void Recargar() => _behavior.Recargar(Nombre);
}