namespace Design_Pattern;

public class MoneyBack : ICreditCard
{
    public string GetCardType() => "MoneyBack";
    public int GetCreditLimit() => 15000;
    public int GetAnnualCharge() => 500;
}