namespace Design_Pattern;

public class TitaniumFactory : CreditCardFactory
{
    protected override ICreditCard MakeProduct()
    {
        ICreditCard card = new Titanium();
        return card;
    }
}