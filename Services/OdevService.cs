using Firebase.Database;
using Firebase.Database.Query;
using OdevTakip.Models;

namespace OdevTakip.Services
{
    public class OdevService
    {
        // Kendi Firebase Linkini Buraya Yapıştır
        private const string FirebaseUrl = "https://odevtakipapp-78ab3-default-rtdb.firebaseio.com/";
        private readonly FirebaseClient firebaseClient;

        public OdevService()
        {
            firebaseClient = new FirebaseClient(FirebaseUrl);
        }

        public async Task OdevEkle(Odev odev)
        {
            await firebaseClient.Child("Odevler").PostAsync(odev);
        }

        public async Task OdevGuncelle(Odev odev)
        {
            if (string.IsNullOrEmpty(odev.Id)) return;
            await firebaseClient.Child("Odevler").Child(odev.Id).PutAsync(odev);
        }

        public async Task OdevSil(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            await firebaseClient.Child("Odevler").Child(id).DeleteAsync();
        }

        public async Task<List<Odev>> OdevleriGetir()
        {
            try
            {
                var items = await firebaseClient.Child("Odevler").OnceAsync<dynamic>();
                var liste = new List<Odev>();

                foreach (var item in items)
                {
                    var odev = new Odev
                    {
                        Id = item.Key,
                        Baslik = (string?)item.Object.Baslik ?? "İsimsiz",
                        Aciklama = (string?)item.Object.Aciklama ?? "",
                        Tarih = (string?)item.Object.Tarih ?? "",
                        TamamlandiMi = (bool?)item.Object.TamamlandiMi ?? false
                    };
                    liste.Add(odev);
                }
                return liste;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"HATA: {ex.Message}");
                return new List<Odev>();
            }
        }
    }
}