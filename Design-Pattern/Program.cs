//The Abstract Factory Design Pattern consists of the following components:

//AbstractFactory: Declares an interface for operations that create abstract products.This will be an interface for operations that will create Abstract Product objects.
//ConcreteFactory: Implements the operations to create concrete product objects.These classes implement the Abstract Factory interface and provide implementations for the interface methods. We can use these concrete classes to create concrete product objects.
//AbstractProduct: Declares an interface for a type of product object.These are going to be interfaces for creating abstract products.Here, we need to define the Operations a Product should have.
//ConcreteProduct: Implements the AbstractProduct interface. These are the classes that implement the Abstract Product interface.
//Client: Uses interfaces declared by AbstractFactory and AbstractProduct classes. This class will use our Abstract Factory and Abstract Product interfaces to create a family of products.

//Client Code
// Fetch the Regular Bike and Car Details
// Creating RegularVehicleFactory instance
using Design_Pattern;

IVehicleFactory regularVehicleFactory = new RegularVehicleFactory();
//regularVehicleFactory.CreateBike() will create and return Regular Bike
IBike regularBike = regularVehicleFactory.CreateBike();
regularBike.GetDetails();
//regularVehicleFactory.CreateCar() will create and return Regular Car
ICar regularCar = regularVehicleFactory.CreateCar();
regularCar.GetDetails();

// Fetch the Sports Bike and Car Details Created
// Creating SportsVehicleFactory instance 
IVehicleFactory sportsVehicleFactory = new SportsVehicleFactory();
//sportsVehicleFactory.CreateBike() will create and return Sports Bike
IBike sportsBike = sportsVehicleFactory.CreateBike();
sportsBike.GetDetails();
//sportsVehicleFactory.CreateCar() will create and return Sports Car
ICar sportsCar = sportsVehicleFactory.CreateCar();
sportsCar.GetDetails();

Console.ReadKey();