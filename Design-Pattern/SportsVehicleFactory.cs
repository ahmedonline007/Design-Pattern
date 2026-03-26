namespace Design_Pattern;

public class SportsVehicleFactory : IVehicleFactory
{
    public ICar CreateCar()
    {
        return new SportsCar();
    }
    public IBike CreateBike()
    {
        return new SportsBike();
    }
}