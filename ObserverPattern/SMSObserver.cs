using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPattern
{
    internal class SMSObserver : IObserver
    {
        public void update(string message)
        {
            Console.WriteLine($"SMS notification sent :{message}");
        }
    }
}
