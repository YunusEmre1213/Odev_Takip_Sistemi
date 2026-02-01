namespace OdevTakip.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() { InitializeComponent(); }

    private void OgrenciGirisi_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new AnaSayfaTabbed(false);
    }

    private async void YoneticiGirisi_Clicked(object sender, EventArgs e)
    {
        string sifre = await DisplayPromptAsync("Giriþ", "Þifre:", "Giriþ", "Ýptal");
        if (sifre == "1234") Application.Current.MainPage = new AnaSayfaTabbed(true);
    }
}