using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class TurnOffCommand : ICommand
    {
        private Appliance _appliance;
        public TurnOffCommand(Appliance appliance)
        {
            _appliance = appliance;
        }

        public void Execute()
        {
            _appliance.TurnOff();
        }

        public void Undo()
        {
            _appliance.TurnOn();
        }
    }
}
