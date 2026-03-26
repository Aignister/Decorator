public abstract class WeaponDecorator : WeaponComponent
{
    protected WeaponComponent _weapon;
    public WeaponDecorator(WeaponComponent weapon)
    {
        _weapon = weapon;
    }

    public override void Disparar() => _weapon.Disparar();
    public override void Inspeccionar() => _weapon.Inspeccionar();
    public override void Recargar() => _weapon.Recargar();
}