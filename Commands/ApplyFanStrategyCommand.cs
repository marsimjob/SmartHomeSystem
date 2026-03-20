using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class ApplyFanStrategyCommand : ICommand
    {
        private Fan _appliance;
        private int _previousFanPower;

        public ApplyFanStrategyCommand(Fan appliance)
        {
            _appliance = appliance;
        }

        public void Execute()
        {
            _previousFanPower = _appliance.FanPower;
            _appliance.ApplyStrategy();
        }

        public void Undo()
        {
            _appliance.FanPower = _previousFanPower;
        }
    }
}
