namespace Design_Pattern;

public class Platinum : ICreditCard
{
    public string GetCardType() => "Platinum";
    public int GetCreditLimit() => 50000;
    public int GetAnnualCharge() => 2500;
}
