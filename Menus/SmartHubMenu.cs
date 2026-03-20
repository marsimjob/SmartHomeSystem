using static HobbyRoom.Menus.MenuHelper;

namespace HobbyRoom.Menus
{
    public static class SmartHubMenuHandler
    {
        public static void Show(SmartHomeFacade facade)
        {
            int choice = ShowMenu("SmartHub (All Appliances)", new[]
            {
                "Turn On All",
                "Turn Off All",
                "Back"
            });

            switch (choice)
            {
                case 0:
                    facade.RunCommand(facade.Hub.CreateTurnOnAllCommand());
                    Log("SmartHub: All appliances turned on");
                    break;
                case 1:
                    facade.RunCommand(facade.Hub.CreateTurnOffAllCommand());
                    Log("SmartHub: All appliances turned off");
                    break;
                case 2: return;
            }
            WaitForKey();
        }
    }
}
