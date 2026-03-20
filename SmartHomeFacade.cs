using System;
using System.Collections.Generic;

namespace HobbyRoom
{
    public class SmartHomeFacade
    {
        private readonly SmartHub _hub;
        private readonly RemoteControl _remote;
        private readonly List<Appliance> _devices = new List<Appliance>();
        private IModeStrategy _currentMode;

        public IModeStrategy CurrentMode => _currentMode;

        public SmartHomeFacade(SmartHub hub, RemoteControl remote)
        {
            _hub = hub;
            _remote = remote;
            _currentMode = new NormalMode();
        }

        public void AddDevice(Appliance appliance)
        {
            _devices.Add(appliance);
            _hub.AddAppliance(appliance);
        }

        public bool RunCommand(ICommand command)
        {
            if (!_currentMode.CanExecute(command))
            {
                var prev = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [BLOCKED] {_currentMode.ModeName} mode does not allow this command.");
                Console.ResetColor();
                return false;
            }
            _remote.ExecuteCommand(command);
            return true;
        }

        public void UndoLast()
        {
            _remote.UndoLastCommand();
        }

        public void ReplayLast(int n)
        {
            _remote.ReplayLast(n);
        }

        public void SetMode(IModeStrategy mode)
        {
            _currentMode = mode;
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  System mode set to: {mode.ModeName}");
            Console.ResetColor();

            if (mode is PartyMode)
                RunPartyRoutine();
        }

        private void RunPartyRoutine()
        {
            foreach (var device in _devices)
            {
                if (device is Lamp lamp)
                {
                    _remote.ExecuteCommand(new TurnOnCommand(lamp));
                    _remote.ExecuteCommand(new ChangeLightModeCommand(lamp, LightMode.LED));
                }
            }
        }

        public void MorningRoutine()
        {
            Console.WriteLine("  Running Morning Routine...");
            foreach (var device in _devices)
            {
                if (device is Lamp lamp)
                {
                    _remote.ExecuteCommand(new TurnOnCommand(lamp));
                    _remote.ExecuteCommand(new ChangeLightModeCommand(lamp, LightMode.Warm));
                }
                else if (device is TV tv)
                {
                    _remote.ExecuteCommand(new TurnOnCommand(tv));
                    _remote.ExecuteCommand(new ChangeChannelCommand(tv, 1));
                }
            }
        }

        public void NightRoutine()
        {
            Console.WriteLine("  Running Night Routine...");
            foreach (var device in _devices)
            {
                _remote.ExecuteCommand(new TurnOffCommand(device));
            }
        }

        public void GetStatus()
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  === Smart Home Status (Mode: {_currentMode.ModeName}) ===");
            Console.ResetColor();
            foreach (var device in _devices)
            {
                string status = device.isOn ? "ON" : "OFF";
                string extra = device switch
                {
                    Lamp l => $"Mode: {l.CurentMode}",
                    TV t => $"Ch: {t.Channel}, Vol: {t.Volume}, Mode: {t.CurrentMode}",
                    Fan f => $"Power: {f.FanPower}, Temp: {f.Degrees}°",
                    GameConsole g => $"Sleep: {g.SleepMode}, Account: {g.AccountName ?? "N/A"}",
                    _ => ""
                };
                Console.WriteLine($"    {device.Name}: {status} ({extra})");
            }
        }

        public SmartHub Hub => _hub;
    }
}
