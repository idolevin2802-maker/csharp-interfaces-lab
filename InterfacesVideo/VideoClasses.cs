using System;

public class Bird : Animal, IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Flapping wings");
    }
}

public class Airplane : Vehicle, IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Jet engines");
    }
}

public class Superman : SuperHero, IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Up, up and away");
    }
}

public class ElectricCar : Vehicle, IChargeable
{
    public Battery { get; set; } = 0;

    public void Charge()
    {
    Battery = 100;
    Console.WriteLine("Charging electric car");
    }
    
    public string ChargingStatus()
    {
    if (Battery >= 50)
        return "ready";
    if (Battery >= 20)
        return "low";
  
        return "empty";
    }
}

public class Phone : Device, IChargeable
{
    public int Battery { get; set; } = 0;
    public void Charge()
    {
        Battery = 100;
        Console.WriteLine("Charging phone");
    }
    public string ChargingStatus()
    {
        if (Battery >= 40)
            return "ready";
        if (Battery >= 15)
            return "low";

        return "empty";
    }
}

public class RobotVacuum : Appliance, IChargeable
{
    public int Battery { get; set; } = 0;
    public void Charge()
    {
        Battery = 100;
        Console.WriteLine("Charging robot vacuum");
    }
    public string ChargingStatus()
    {
        if (Battery >= 20)
            return "ready";
        if (Battery >= 5)
            return "low";

        return "empty";
    }
}
