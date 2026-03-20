using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class ChangeChannelCommand : ICommand
    {
        private TV _appliance;
        private int _channel = 1;
        private int _previousChannel;
        public ChangeChannelCommand(TV appliance, int channel)
        {
            _appliance = appliance;
            _channel = channel;
        }

        public void Execute()
        {
            _previousChannel = _appliance.Channel;
            _appliance.ChangeChannel(_channel);
        }

        public void Undo()
        {
            _appliance.ChangeChannel(_previousChannel);
        }
    }
}
