namespace HobbyRoom
{
    public class PartyMode : IModeStrategy
    {
        public string ModeName => "Party";

        public bool CanExecute(ICommand command) => true;
    }
}
