using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace HobbyRoom
{
    public class ManualStrategy : IFanStrategy
    {

        private int _speedUnit;

        public ManualStrategy(int speedUnit)
        {
            _speedUnit = speedUnit;
        }

        public void AdjustFan(Fan fan)
        {
            fan.FanPower = Math.Clamp(fan.FanPower + _speedUnit, 1, 3);
            fan.NotifyObservers($"{fan.Name} fan power set to {fan.FanPower}");
        }
    }
}
