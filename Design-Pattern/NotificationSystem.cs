namespace Design_Pattern;
//Client Code
public class NotificationSystem
{
    public void NotifyUser(NotifierFactory factory, string message)
    {
        INotifier notifier = factory.CreateNotifier();
        notifier.SendNotification(message);
    }
}