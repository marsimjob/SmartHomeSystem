namespace HobbyRoom
{
    public class NormalMode : IModeStrategy
    {
        public string ModeName => "Normal";

        public bool CanExecute(ICommand command) => true;
    }
}
