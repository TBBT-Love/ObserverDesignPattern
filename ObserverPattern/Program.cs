// See https://aka.ms/new-console-template for more information
using ObserverPattern;

Console.WriteLine("Hello, World!");


IObserver email = new EmailObserver();
IObserver sms = new SMSObserver();
IObserver push = new PushNotificationObserver();



NotificationService notificationService = new NotificationService();

notificationService.register(email);

notificationService.register(sms);

notificationService.register(push);

notificationService.SetMessage("Order 1234 has been sent!!!");

Console.ReadLine();