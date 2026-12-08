namespace ProyectoProgramado2Grupo4
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "ProyectoProgramado2Grupo4" };
        }
    }
}
