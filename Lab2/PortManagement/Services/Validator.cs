using PortManagement.Models;

namespace PortManagement.Services;

public static class Validator
{
    public static bool CanLoad(Ship ship, Container cont)
    {
        if (ship.GetCurrentContainers().Count >= ship.MaxNumberOfAllContainers) return false;
        if (ship.GetCurrentContainers().Sum(c => c.Weight) + cont.Weight > ship.TotalWeightCapacity) return false;

        if (cont is HeavyContainer && ship.GetCurrentContainers().Count(c => c is HeavyContainer) >= ship.MaxNumberOfHeavyContainers)
            return false;
        if (cont is RefrigeratedContainer && ship.GetCurrentContainers().Count(c => c is RefrigeratedContainer) >= ship.MaxNumberOfRefrigeratedContainers)
            return false;
        if (cont is LiquidContainer && ship.GetCurrentContainers().Count(c => c is LiquidContainer) >= ship.MaxNumberOfLiquidContainers)
            return false;

        return true;
    }
}
