using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class SleepModeSwitchCommand : ICommand
    {
        private GameConsole _appliance;

        public SleepModeSwitchCommand(GameConsole appliance)
        {
            _appliance = appliance;
        }

        public void Execute()
        {
            _appliance.SleepModeSwitch();
        }

        public void Undo()
        {
            _appliance.SleepModeSwitch();
        }
    }
}
