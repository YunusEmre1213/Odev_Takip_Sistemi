using OdevTakip.Models;
using OdevTakip.ViewModels;

namespace OdevTakip
{
    public partial class MainPage : ContentPage
    {
        public MainPage(bool yoneticiMi)
        {
            InitializeComponent();
            BindingContext = new MainViewModel(yoneticiMi);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is MainViewModel vm) vm.YenileCommand.Execute(null);
        }

        private void Kart_Tapped(object sender, TappedEventArgs e)
        {
            var odev = e.Parameter as Odev;
            if (odev != null)
            {
                odev.TamamlandiMi = !odev.TamamlandiMi;
                if (BindingContext is MainViewModel vm) vm.DurumDegistirCommand.Execute(odev);
            }
        }
    }
}