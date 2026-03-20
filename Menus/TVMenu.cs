using static HobbyRoom.Menus.MenuHelper;

namespace HobbyRoom.Menus
{
    public static class TVMenuHandler
    {
        public static void Show(TV tv, SmartHomeFacade facade)
        {
            int choice = ShowMenu($"TV (On: {tv.isOn}, Ch: {tv.Channel}, Vol: {tv.Volume}, Mode: {tv.CurrentMode})", new[]
            {
                "Turn On",
                "Turn Off",
                "Change Channel",
                "Adjust Volume",
                "Change TV Mode",
                "Back"
            });

            switch (choice)
            {
                case 0:
                    facade.RunCommand(new TurnOnCommand(tv));
                    Log($"{tv.Name} turned on");
                    break;
                case 1:
                    facade.RunCommand(new TurnOffCommand(tv));
                    Log($"{tv.Name} turned off");
                    break;
                case 2:
                    Console.Write("\n  Enter channel number: ");
                    if (int.TryParse(Console.ReadLine(), out int channel))
                    {
                        int prevChannel = tv.Channel;
                        facade.RunCommand(new ChangeChannelCommand(tv, channel));
                        Log($"{tv.Name} channel changed from {prevChannel} to {channel}");
                    }
                    break;
                case 3:
                    Console.Write("\n  Adjust volume by (+/-): ");
                    if (int.TryParse(Console.ReadLine(), out int amount))
                    {
                        int prevVol = tv.Volume;
                        facade.RunCommand(new AdjustVolumeCommand(tv, amount));
                        Log($"{tv.Name} volume adjusted from {prevVol} to {tv.Volume}");
                    }
                    break;
                case 4:
                    int modeChoice = ShowMenu("Select TV Mode", new[] { "Movie", "Game", "Sports", "Back" });
                    if (modeChoice < 3)
                    {
                        var mode = modeChoice switch { 0 => TVMode.Movie, 1 => TVMode.Game, _ => TVMode.Sports };
                        var prevMode = tv.CurrentMode;
                        facade.RunCommand(new ChangeTVModeCommand(tv, mode));
                        Log($"{tv.Name} mode changed from {prevMode} to {mode}");
                    }
                    break;
                case 5: return;
            }
            WaitForKey();
        }
    }
}
