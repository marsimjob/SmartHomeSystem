using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class AdjustVolumeCommand : ICommand
    {
        private TV _appliance;
        private int _amount;

        public AdjustVolumeCommand(TV appliance, int amount)
        {
            _appliance = appliance;
            _amount = amount;
        }

        public void Execute()
        {
            _appliance.AdjustVolume(_amount);
        }

        public void Undo()
        {
            _appliance.AdjustVolume(-_amount);
        }
    }
}
