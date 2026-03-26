namespace Design_Pattern;
// The ProductA1 class
// Concrete Products are going to be created by corresponding Concrete Factories.
// The following RegularBike Product Belongs to the Bike product family
//Creating Concrete Products
public class RegularBike : IBike
{
    public void GetDetails()
    {
        Console.WriteLine("Fetching RegularBike Details..");
    }
}