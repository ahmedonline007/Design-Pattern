namespace Design_Pattern;

public class MoneyBackFactory : CreditCardFactory
{
    protected override ICreditCard MakeProduct()
    {
        ICreditCard card = new MoneyBack();
        return card;
    }
}