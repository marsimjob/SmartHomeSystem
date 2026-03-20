using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public abstract class Appliance : ISubject
    {
        List<IObserver> observers = new List<IObserver>();
        public required string Name { get; set; }
        public required string Description { get; set; }
        public bool isOn { get; set; }

        public virtual void TurnOn()
            {
            isOn = true;
            NotifyObservers($"{Name} turned on");
        }

        public virtual void TurnOff(
)
        {
            isOn = false;
            NotifyObservers($"{Name} turned off");
        }
        public void AddObserver(IObserver observer)
        {
            observers.Add(observer);
            NotifyObservers($"{Name} is being listened to...");
        }
        public void RemoveObserver(IObserver observer)
        {
            observers.Remove(observer);
            NotifyObservers($"Stop listneing to {Name}...");
        }

        public void NotifyObservers(string message)
        {
            foreach (var observer in observers)
            {
                observer.Update(message);
            }
        }
    }
}
