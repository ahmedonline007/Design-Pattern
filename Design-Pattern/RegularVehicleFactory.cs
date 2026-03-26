namespace Design_Pattern;

public class RegularVehicleFactory : IVehicleFactory
{
    public ICar CreateCar()
    {
        return new RegularCar();
    }
    public IBike CreateBike()
    {
        return new RegularBike();
    }
}