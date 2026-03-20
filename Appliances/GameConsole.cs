using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class GameConsole : Appliance
    {
        public bool SleepMode {  get; set; }
        public string? AccountName { get; set; }

        public void SleepModeSwitch()
        {
            if (isOn)
            {
                SleepMode = !SleepMode;
            }
        }

        public void SwitchAccount(string accountName)
        {
            AccountName = accountName;
            Console.WriteLine($"Logged in as {accountName}");
        }
    }
}
