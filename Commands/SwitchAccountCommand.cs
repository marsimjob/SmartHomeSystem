using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class SwitchAccountCommand : ICommand
    {
        private GameConsole _appliance;
        private string _accountName;
        private string? _previousAccountName;

        public SwitchAccountCommand(GameConsole appliance, string accountName)
        {
            _appliance = appliance;
            _accountName = accountName;
        }

        public void Execute()
        {
            _previousAccountName = _appliance.AccountName;
            _appliance.SwitchAccount(_accountName);
        }

        public void Undo()
        {
            if (_previousAccountName != null)
                _appliance.SwitchAccount(_previousAccountName);
        }
    }
}
