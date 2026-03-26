namespace Design_Pattern;
// The ProductB1 class
// Concrete Products are going to be created by corresponding Concrete Factories.
// The following SportsBike Product Belongs to the Bike product family
//Creating Concrete Products
public class SportsBike : IBike
{
    public void GetDetails()
    {
        Console.WriteLine("Fetching SportsBike Details..");
    }
}