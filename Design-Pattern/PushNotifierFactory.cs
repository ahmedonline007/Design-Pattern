namespace Design_Pattern;
//Concrete Creators
public class PushNotifierFactory : NotifierFactory
{
    public override INotifier CreateNotifier()
    {
        return new PushNotifier();
    }
}