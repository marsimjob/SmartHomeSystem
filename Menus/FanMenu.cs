using static HobbyRoom.Menus.MenuHelper;

namespace HobbyRoom.Menus
{
    public static class FanMenuHandler
    {
        public static void Show(Fan fan, SmartHomeFacade facade)
        {
            int choice = ShowMenu($"Fan (On: {fan.isOn}, Power: {fan.FanPower}, Temp: {fan.Degrees}°)", new[]
            {
                "Turn On",
                "Turn Off",
                "Manual Adjust (+1)",
                "Manual Adjust (-1)",
                "Auto Adjust (by temperature)",
                "Set Room Temperature",
                "Back"
            });

            switch (choice)
            {
                case 0:
                    facade.RunCommand(new TurnOnCommand(fan));
                    Log($"{fan.Name} turned on");
                    break;
                case 1:
                    facade.RunCommand(new TurnOffCommand(fan));
                    Log($"{fan.Name} turned off");
                    break;
                case 2:
                    fan.Strategy = new ManualStrategy(1);
                    int prevPower = fan.FanPower;
                    facade.RunCommand(new ApplyFanStrategyCommand(fan));
                    Log($"{fan.Name} power increased from {prevPower} to {fan.FanPower}");
                    break;
                case 3:
                    fan.Strategy = new ManualStrategy(-1);
                    int prevPower2 = fan.FanPower;
                    facade.RunCommand(new ApplyFanStrategyCommand(fan));
                    Log($"{fan.Name} power decreased from {prevPower2} to {fan.FanPower}");
                    break;
                case 4:
                    fan.Strategy = new AutoStrategy();
                    int prevPower3 = fan.FanPower;
                    facade.RunCommand(new ApplyFanStrategyCommand(fan));
                    Log($"{fan.Name} auto-adjusted from power {prevPower3} to {fan.FanPower} (temp: {fan.Degrees}°)");
                    break;
                case 5:
                    Console.Write("\n  Enter temperature: ");
                    if (float.TryParse(Console.ReadLine(), out float degrees))
                    {
                        fan.Degrees = degrees;
                        Log($"{fan.Name} room temperature set to {degrees}°");
                    }
                    break;
                case 6: return;
            }
            WaitForKey();
        }
    }
}
