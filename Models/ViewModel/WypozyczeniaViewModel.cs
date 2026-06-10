namespace Biblioteka.Models.ViewModel
{
    public class WypozyczeniaViewModel
    {
        public int Id { get; set; }
        public string Tytul { get; set; } // ksiazka
        public string Autor { get; set; }
        public string Imie { get; set; }//czytelnik
        public string Nazwisko { get; set; }
        public DateTime DataWypozyczenia { get; set; } //wypozyczenie
        public DateTime DataZwrotu { get; set; }

    }
}
