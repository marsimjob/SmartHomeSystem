using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HobbyRoom
{
    public class SmartHub
    {
        private List<Appliance> _appliances = new List<Appliance>();

        public void AddAppliance(Appliance appliance)
        {
            _appliances.Add(appliance);
        }

        public MacroCommand CreateTurnOnAllCommand()
        {
            var commands = _appliances.Select(a => (ICommand)new TurnOnCommand(a)).ToList();
            return new MacroCommand(commands);
        }

        public MacroCommand CreateTurnOffAllCommand()
        {
            var commands = _appliances.Select(a => (ICommand)new TurnOffCommand(a)).ToList();
            return new MacroCommand(commands);
        }
    }
}
