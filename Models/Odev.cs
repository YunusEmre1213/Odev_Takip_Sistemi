using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OdevTakip.Models
{
    public class Odev : INotifyPropertyChanged
    {
        public string? Id { get; set; }
        public string? Baslik { get; set; }
        public string? Aciklama { get; set; }
        public string? Tarih { get; set; }

        private bool _tamamlandiMi;
        public bool TamamlandiMi
        {
            get => _tamamlandiMi;
            set
            {
                if (_tamamlandiMi != value)
                {
                    _tamamlandiMi = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DurumMetni));
                }
            }
        }

        public string DurumMetni => TamamlandiMi ? "Tamamlandı" : "Bekliyor";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}