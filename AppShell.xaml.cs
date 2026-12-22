namespace BreakOut
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Register routes for navigation
            Routing.RegisterRoute("Game", typeof(Game));
            Routing.RegisterRoute("Settings", typeof(Settings));
        }
    }
}
