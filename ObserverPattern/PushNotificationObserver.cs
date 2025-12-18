using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPattern
{
    internal class PushNotificationObserver : IObserver
    {
        public void update(string message)
        {
            Console.WriteLine($"Push notification sent :{message}");
        }
    }
}
