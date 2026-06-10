namespace Biblioteka.Models
{
    public class BibliotekaKsiazki
    {
        public int Id { get; set; }
        public int KsiazkaId { get; set; }
        public Ksiazka Ksiazka { get; set; }
        public int BibliotekaId { get; set; }
        public Bibliotekaa Biblioteka { get; set; }
    }
}
