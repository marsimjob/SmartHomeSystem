namespace HobbyRoom
{
    public interface IModeStrategy
    {
        string ModeName { get; }
        bool CanExecute(ICommand command);
    }
}
