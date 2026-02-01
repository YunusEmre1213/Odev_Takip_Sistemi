namespace OdevTakip.Views;

public partial class PomodoroPage : ContentPage
{
    private IDispatcherTimer _timer;
    private int _kalanSaniye = 25 * 60;
    private bool _calisiyorMu = false;

    public PomodoroPage()
    {
        InitializeComponent();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        _kalanSaniye--;
        lblSure.Text = TimeSpan.FromSeconds(_kalanSaniye).ToString(@"mm\:ss");

        if (_kalanSaniye <= 0)
        {
            _timer.Stop();
            DisplayAlert("Süre Bitti!", "Mola zamaný!", "Tamam");
            Sifirla();
        }
    }

    private void Baslat_Clicked(object sender, EventArgs e)
    {
        if (_calisiyorMu) { _timer.Stop(); _calisiyorMu = false; (sender as Button).Text = "DEVAM ET"; }
        else { _timer.Start(); _calisiyorMu = true; (sender as Button).Text = "DURAKLAT"; }
    }

    private void Sifirla_Clicked(object sender, EventArgs e) { Sifirla(); }

    private void Sifirla()
    {
        _timer.Stop(); _calisiyorMu = false; _kalanSaniye = 25 * 60; lblSure.Text = "25:00";
    }
}