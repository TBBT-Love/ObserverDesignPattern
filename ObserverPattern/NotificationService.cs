using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPattern
{
    internal class NotificationService : ISubject
    {
        List<IObserver> _observerList = new List<IObserver>();
        private string? _message;
        public void Notify()
        {
            foreach (var observer in _observerList)
            {
                observer.update(_message);
            }
        }

        public void register(IObserver observer)
        {
            _observerList.Add(observer);
        }

        public void Unregister(IObserver observer)
        {
            _observerList.Remove(observer);

        }
        public void SetMessage(string message)
        {
            _message = message;
            Notify();
        }
    }
}
