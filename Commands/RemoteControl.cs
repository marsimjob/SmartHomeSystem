using System;
using System.Collections.Generic;
using System.Linq;

namespace HobbyRoom
{
    public class RemoteControl
    {
        private RemoteControl() { }
        private static RemoteControl _instance = new RemoteControl();
        public static RemoteControl GetRemoteControl() { return _instance; }

        private List<ICommand> _commandHistory = new List<ICommand>();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _commandHistory.Add(command);
        }

        public void UndoLastCommand()
        {
            if (_commandHistory.Count > 0)
            {
                var last = _commandHistory[^1];
                last.Undo();
                _commandHistory.RemoveAt(_commandHistory.Count - 1);
            }
        }

        public void ReplayLast(int n)
        {
            var toReplay = _commandHistory.TakeLast(n).ToList();
            foreach (var cmd in toReplay)
            {
                cmd.Execute();
                _commandHistory.Add(cmd);
            }
        }

        public IReadOnlyList<ICommand> GetHistory() => _commandHistory.AsReadOnly();
    }
}
