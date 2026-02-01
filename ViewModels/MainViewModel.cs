using System.Collections.ObjectModel;
using System.Windows.Input;
using OdevTakip.Models;
using OdevTakip.Services;

namespace OdevTakip.ViewModels
{
    public class MainViewModel : BindableObject
    {
        private readonly OdevService _service;

        // Komutlar
        public ICommand EkleCommand { get; }
        public ICommand YenileCommand { get; }
        public ICommand DurumDegistirCommand { get; }
        public ICommand TemizleCommand { get; }

        // Listemiz
        public ObservableCollection<Odev> OdevListesi { get; set; } = new();

        // Özellikler
        private string? _yeniOdevBaslik;
        public string? YeniOdevBaslik
        {
            get => _yeniOdevBaslik;
            set { _yeniOdevBaslik = value; OnPropertyChanged(); }
        }

        public bool IsYonetici { get; set; }

        // --- GAMIFICATION (OYUNLAŞTIRMA) ---
        private int _toplamPuan;
        public int ToplamPuan
        {
            get => _toplamPuan;
            set { _toplamPuan = value; OnPropertyChanged(); }
        }

        private string _rutbe = "Çaylak";
        public string Rutbe
        {
            get => _rutbe;
            set { _rutbe = value; OnPropertyChanged(); }
        }

        private double _seviyeIlerleme;
        public double SeviyeIlerleme
        {
            get => _seviyeIlerleme;
            set { _seviyeIlerleme = value; OnPropertyChanged(); }
        }

        public MainViewModel(bool yoneticiMi)
        {
            IsYonetici = yoneticiMi;
            _service = new OdevService();

            EkleCommand = new Command(async () => await OdevEkle());
            YenileCommand = new Command(async () => await VerileriGetir());
            DurumDegistirCommand = new Command<Odev>(async (odev) => await DurumGuncelle(odev));
            TemizleCommand = new Command(async () => await TamamlananlariTemizle());
        }

        private void PuanHesapla()
        {
            int tamamlanan = OdevListesi.Where(x => x.TamamlandiMi).Count();
            ToplamPuan = tamamlanan * 10;

            if (ToplamPuan < 50) Rutbe = "Çaylak Öğrenci 👶";
            else if (ToplamPuan < 150) Rutbe = "Soru Avcısı 🏹";
            else if (ToplamPuan < 300) Rutbe = "LGS Savaşçısı ⚔️";
            else if (ToplamPuan < 500) Rutbe = "Fen Lisesi Adayı 🎓";
            else Rutbe = "Profesör 🧠";

            SeviyeIlerleme = (ToplamPuan % 100) / 100.0;
        }

        private async Task OdevEkle()
        {
            if (string.IsNullOrWhiteSpace(YeniOdevBaslik)) return;

            var yeniOdev = new Odev
            {
                Baslik = YeniOdevBaslik,
                Tarih = DateTime.Now.ToString("dd.MM HH:mm"),
                TamamlandiMi = false
            };

            await _service.OdevEkle(yeniOdev);
            YeniOdevBaslik = string.Empty;
            await VerileriGetir();
        }

        private async Task DurumGuncelle(Odev odev)
        {
            if (odev == null) return;
            await _service.OdevGuncelle(odev);
            PuanHesapla(); // Durum değişince puanı tekrar hesapla
        }

        private async Task TamamlananlariTemizle()
        {
            var silinecekler = OdevListesi.Where(x => x.TamamlandiMi).ToList();
            if (silinecekler.Count == 0) return;

            bool cevap = await Application.Current.MainPage.DisplayAlert("Temizlik",
                $"{silinecekler.Count} görev silinecek. Emin misin?", "Evet", "Hayır");

            if (!cevap) return;

            foreach (var odev in silinecekler) await _service.OdevSil(odev.Id);
            await VerileriGetir();
        }

        private async Task VerileriGetir()
        {
            try
            {
                var data = await _service.OdevleriGetir();
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    OdevListesi.Clear();
                    foreach (var item in data) OdevListesi.Add(item);
                    PuanHesapla();
                });
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }
    }
}