namespace HobbyRoom.Setup
{
    public class HobbyRoomSetup
    {
        public Lamp DeskLamp { get; }
        public TV TV { get; }
        public Fan Fan { get; }
        public GameConsole GameConsole { get; }
        public SmartHomeFacade Facade { get; }

        public HobbyRoomSetup()
        {
            // Create appliances
            DeskLamp = new Lamp { Name = "Desk Lamp", Description = "Left lamp next to the window." };
            TV = new TV { Name = "Living Room TV", Description = "55 inch smart TV", Channel = 1, Volume = 50, CurrentMode = TVMode.Movie };
            Fan = new Fan { Name = "Small Fan", Description = "Smallest fan in the room", Degrees = 22 };
            GameConsole = new GameConsole { Name = "Game Console", Description = "Next-gen gaming console" };

            // Register all three observers
            var logger = Logger.GetLogger();
            var dashboard = Dashboard.GetDashboard();
            var audit = Audit.GetAudit();

            DeskLamp.AddObserver(logger);
            DeskLamp.AddObserver(dashboard);
            DeskLamp.AddObserver(audit);

            TV.AddObserver(logger);
            TV.AddObserver(dashboard);
            TV.AddObserver(audit);

            Fan.AddObserver(logger);
            Fan.AddObserver(dashboard);
            Fan.AddObserver(audit);

            GameConsole.AddObserver(logger);
            GameConsole.AddObserver(dashboard);
            GameConsole.AddObserver(audit);

            // Setup Facade
            var hub = new SmartHub();
            var remote = RemoteControl.GetRemoteControl();
            Facade = new SmartHomeFacade(hub, remote);

            Facade.AddDevice(DeskLamp);
            Facade.AddDevice(TV);
            Facade.AddDevice(Fan);
            Facade.AddDevice(GameConsole);
        }
    }
}
