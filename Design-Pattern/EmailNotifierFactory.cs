namespace Design_Pattern;
//Concrete Creators
public class EmailNotifierFactory : NotifierFactory
{
    public override INotifier CreateNotifier()
    {
        return new EmailNotifier();
    }
}