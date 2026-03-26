namespace Design_Pattern;
// Creating Abstract Factory
public interface IVehicleFactory
{
    ICar CreateCar();
    IBike CreateBike();
}