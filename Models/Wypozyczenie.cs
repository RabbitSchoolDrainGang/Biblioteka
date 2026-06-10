namespace Biblioteka.Models
{
    public class Wypozyczenie
    {
        public int Id { get; set; }
        public int KsiazkaId { get; set; }
        public Ksiazka Ksiazka { get; set; }
        public int CzytelnikId { get; set; }
        public Czytelnik Czytelnik { get; set; }
        public DateTime DataWypozyczenia { get; set; }
        public DateTime DataZwrotu {  get; set; }
    }
}
