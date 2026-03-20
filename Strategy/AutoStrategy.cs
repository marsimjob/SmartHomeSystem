using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace HobbyRoom
{
    public class AutoStrategy : IFanStrategy
    {
        public void AdjustFan(Fan fan)
        {
            // Check degrees in room
            // Adjust
            if (fan.Degrees < 20)
            { fan.FanPower = 1; }
            else if (fan.Degrees >= 20 && fan.Degrees < 26)
            { fan.FanPower = 2; }
            else
            {fan. FanPower = 3; }
            fan.NotifyObservers($"{fan.Name} auto adjust fan power to {fan.FanPower}");
        }
    }
}
