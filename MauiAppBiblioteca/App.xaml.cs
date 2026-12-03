using MauiAppBiblioteca.Views;

namespace MauiAppBiblioteca
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Tema claro para que los textos se vean igual en cualquier dispositivo
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new NavigationPage(new AutoresPage())
            {
                BarBackgroundColor = Color.FromArgb("#1F3A5F"),
                BarTextColor = Colors.White
            })
            {
                Title = "Biblioteca UTN"
            };
#if WINDOWS
            // Tamaño tipo teléfono al ejecutar en Windows
            window.Width = 430;
            window.Height = 820;
#endif
            return window;
        }
    }
}
