using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class ChangeLightModeCommand : ICommand
    {
        private Lamp _appliance;
        private LightMode _mode;
        private LightMode _previousMode;

        public ChangeLightModeCommand(Lamp appliance, LightMode mode)
        {
            _appliance = appliance;
            _mode = mode;
        }

        public void Execute()
        {
            _previousMode = _appliance.CurentMode;
            _appliance.CurentMode = _mode;
        }

        public void Undo()
        {
            _appliance.CurentMode = _previousMode;
        }
    }
}
