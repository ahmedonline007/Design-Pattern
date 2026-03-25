using Design_Pattern;

var notificationSystem = new NotificationSystem();

notificationSystem.NotifyUser(new EmailNotifierFactory(), "This is an email notification.");
notificationSystem.NotifyUser(new PushNotifierFactory(), "This is a push notification.");
notificationSystem.NotifyUser(new SMSNotifierFactory(), "This is an SMS notification.");
Console.ReadKey();