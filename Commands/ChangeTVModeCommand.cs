using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class ChangeTVModeCommand : ICommand
    {
        private TV _appliance;
        private TVMode _mode;
        private TVMode _previousMode;

        public ChangeTVModeCommand(TV appliance, TVMode mode)
        {
            _appliance = appliance;
            _mode = mode;
        }

        public void Execute()
        {
            _previousMode = _appliance.CurrentMode;
            _appliance.ChangeMode(_mode);
        }

        public void Undo()
        {
            _appliance.ChangeMode(_previousMode);
        }
    }
}
