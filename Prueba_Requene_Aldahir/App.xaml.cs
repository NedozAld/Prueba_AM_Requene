namespace Prueba_Requene_Aldahir;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navigationPage = new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Color.FromArgb("#315C4B"),
            BarTextColor = Colors.White
        };

        return new Window(navigationPage);
    }
}
