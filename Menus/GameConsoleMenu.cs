using static HobbyRoom.Menus.MenuHelper;

namespace HobbyRoom.Menus
{
    public static class GameConsoleMenuHandler
    {
        public static void Show(GameConsole gc, SmartHomeFacade facade)
        {
            int choice = ShowMenu($"Game Console (On: {gc.isOn}, Sleep: {gc.SleepMode}, Account: {gc.AccountName ?? "N/A"})", new[]
            {
                "Turn On",
                "Turn Off",
                "Toggle Sleep Mode",
                "Switch Account",
                "Back"
            });

            switch (choice)
            {
                case 0:
                    facade.RunCommand(new TurnOnCommand(gc));
                    Log($"{gc.Name} turned on");
                    break;
                case 1:
                    facade.RunCommand(new TurnOffCommand(gc));
                    Log($"{gc.Name} turned off");
                    break;
                case 2:
                    bool prevSleep = gc.SleepMode;
                    facade.RunCommand(new SleepModeSwitchCommand(gc));
                    Log($"{gc.Name} sleep mode toggled from {prevSleep} to {gc.SleepMode}");
                    break;
                case 3:
                    Console.Write("\n  Enter account name: ");
                    var name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        var prevAccount = gc.AccountName ?? "N/A";
                        facade.RunCommand(new SwitchAccountCommand(gc, name));
                        Log($"{gc.Name} account switched from {prevAccount} to {name}");
                    }
                    break;
                case 4: return;
            }
            WaitForKey();
        }
    }
}
