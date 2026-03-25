public abstract class WeaponDecorator : WeaponComponent
{
    protected WeaponComponent _weapon;
    public WeaponDecorator(WeaponComponent weapon)
    {
        _weapon = weapon;
    }
}