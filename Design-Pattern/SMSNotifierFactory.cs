namespace Design_Pattern;
//Concrete Creators
public class SMSNotifierFactory : NotifierFactory
{
    public override INotifier CreateNotifier()
    {
        return new SMSNotifier();
    }
}