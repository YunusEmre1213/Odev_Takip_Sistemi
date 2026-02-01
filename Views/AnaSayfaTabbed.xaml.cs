namespace OdevTakip.Views;

public partial class AnaSayfaTabbed : TabbedPage
{
    public AnaSayfaTabbed(bool yoneticiMi)
    {
        InitializeComponent();

        var gorevSayfasi = new MainPage(yoneticiMi) { Title = "Görevler" };
        var pomodoroSayfasi = new PomodoroPage() { Title = "Pomodoro" };

        Children.Add(gorevSayfasi);
        Children.Add(pomodoroSayfasi);
    }
}