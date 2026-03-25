namespace Design_Pattern;

public class PlatinumFactory : CreditCardFactory
{
    protected override ICreditCard MakeProduct()
    {
        ICreditCard card = new Platinum();
        return card;
    }
}