namespace Design_Pattern;

public class RegularVehicleFactory : IVehicleFactory
{
    public ICar CreateCar() => new RegularCar();
    public IBike CreateBike() => new RegularBike();
}