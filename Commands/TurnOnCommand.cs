using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class TurnOnCommand : ICommand
    {
        private Appliance _appliance;
        public TurnOnCommand(Appliance appliance)
        {
            _appliance = appliance;
        }

        public void Execute()
        {
            _appliance.TurnOn();
        }

        public void Undo()
        {
            _appliance.TurnOff();
        }
    }
}
