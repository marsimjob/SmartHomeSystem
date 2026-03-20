using static HobbyRoom.Menus.MenuHelper;

namespace HobbyRoom.Menus
{
    public static class LampMenuHandler
    {
        public static void Show(Lamp lamp, SmartHomeFacade facade)
        {
            int choice = ShowMenu($"Desk Lamp (On: {lamp.isOn}, Mode: {lamp.CurentMode})", new[]
            {
                "Turn On",
                "Turn Off",
                "Change Light Mode",
                "Back"
            });

            switch (choice)
            {
                case 0:
                    facade.RunCommand(new TurnOnCommand(lamp));
                    Log($"{lamp.Name} turned on");
                    break;
                case 1:
                    facade.RunCommand(new TurnOffCommand(lamp));
                    Log($"{lamp.Name} turned off");
                    break;
                case 2:
                    int modeChoice = ShowMenu("Select Light Mode", new[] { "Warm", "Cold", "LED", "Back" });
                    if (modeChoice < 3)
                    {
                        var mode = modeChoice switch { 0 => LightMode.Warm, 1 => LightMode.Cold, _ => LightMode.LED };
                        facade.RunCommand(new ChangeLightModeCommand(lamp, mode));
                        Log($"{lamp.Name} light mode changed to {mode}");
                    }
                    break;
                case 3: return;
            }
            WaitForKey();
        }
    }
}
