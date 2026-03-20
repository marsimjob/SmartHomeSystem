namespace HobbyRoom
{
    public class EcoMode : IModeStrategy
    {
        public string ModeName => "Eco";

        public bool CanExecute(ICommand command)
        {
            if (command is MacroCommand)
                return false;

            return true;
        }
    }
}
