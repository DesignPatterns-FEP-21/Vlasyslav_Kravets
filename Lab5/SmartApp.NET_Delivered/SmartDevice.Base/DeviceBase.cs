namespace SmartDevice.Base;

public abstract class DeviceBase
{
    public string Name { get; set; }
    public bool IsOn { get; private set; }

    protected DeviceBase(string name)
    {
        Name = name;
        IsOn = false;
    }

    public virtual void Power(bool on) => IsOn = on;
    public virtual object Status() => new { name = Name, isOn = IsOn };
}
