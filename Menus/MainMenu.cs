using HobbyRoom.Setup;
using static HobbyRoom.Menus.MenuHelper;

namespace HobbyRoom.Menus
{
    public static class MainMenu
    {
        public static void Run(HobbyRoomSetup setup)
        {
            var facade = setup.Facade;

            while (true)
            {
                int choice = ShowMenu($"Hobby Room (Mode: {facade.CurrentMode.ModeName})", new[]
                {
                    $"Desk Lamp      (On: {setup.DeskLamp.isOn}, Mode: {setup.DeskLamp.CurentMode})",
                    $"TV             (On: {setup.TV.isOn}, Ch: {setup.TV.Channel}, Vol: {setup.TV.Volume}, Mode: {setup.TV.CurrentMode})",
                    $"Fan            (On: {setup.Fan.isOn}, Power: {setup.Fan.FanPower}, Temp: {setup.Fan.Degrees}°)",
                    $"Game Console   (On: {setup.GameConsole.isOn}, Sleep: {setup.GameConsole.SleepMode}, Account: {setup.GameConsole.AccountName ?? "N/A"})",
                    "SmartHub        (All Appliances)",
                    "Undo Last Command",
                    "Replay Last N Commands",
                    $"Set System Mode (Current: {facade.CurrentMode.ModeName})",
                    "Morning Routine",
                    "Night Routine",
                    "Exit"
                });

                switch (choice)
                {
                    case 0: LampMenuHandler.Show(setup.DeskLamp, facade); 
                        break;
                    case 1: TVMenuHandler.Show(setup.TV, facade);
                        break;
                    case 2: FanMenuHandler.Show(setup.Fan, facade); 
                        break;
                    case 3: GameConsoleMenuHandler.Show(setup.GameConsole, facade);
                        break;
                    case 4: SmartHubMenuHandler.Show(facade); 
                        break;
                    case 5:
                        facade.UndoLast();
                        Log("Undo last command executed");
                        WaitForKey();
                        break;
                    case 6:
                        ReplayMenu(facade);
                        break;
                    case 7:
                        ModeMenu(facade);
                        break;
                    case 8:
                        facade.MorningRoutine();
                        Log("Morning routine completed");
                        WaitForKey();
                        break;
                    case 9:
                        facade.NightRoutine();
                        Log("Night routine completed");
                        WaitForKey();
                        break;
                    case 10: 
                        return;
                }
            }
        }

        private static void ReplayMenu(SmartHomeFacade facade)
        {
            Console.Write("\n  How many commands to replay? ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                Log($"Replaying last {n} commands...");
                facade.ReplayLast(n);
                Log("Replay completed");
            }
            WaitForKey();
        }

        private static void ModeMenu(SmartHomeFacade facade)
        {
            int choice = ShowMenu("Select System Mode", new[]
            {
                "Normal Mode",
                "Eco Mode",
                "Party Mode",
                "Back"
            });

            switch (choice)
            {
                case 0:
                    facade.SetMode(new NormalMode());
                    Log("System set to Normal mode");
                    break;
                case 1:
                    facade.SetMode(new EcoMode());
                    Log("System set to Eco mode - batch operations blocked");
                    break;
                case 2:
                    facade.SetMode(new PartyMode());
                    Log("System set to Party mode - lamps on with LED");
                    break;
                case 3: return;
            }
            WaitForKey();
        }
    }
}
