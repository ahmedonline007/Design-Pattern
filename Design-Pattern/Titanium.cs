namespace Design_Pattern;

public class Titanium : ICreditCard
{
    public string GetCardType() => "Titanium";
    public int GetCreditLimit() => 25000;
    public int GetAnnualCharge() => 1500;
}