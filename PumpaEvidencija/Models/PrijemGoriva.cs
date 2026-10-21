namespace PumpaEvidencija.Models
{
    public class PrijemGoriva
    {
        public int Id { get; set; }
        public int RezervoarId { get; set; }
        public Rezervoar? Rezervoar { get; set; }//navigaciono svojstvo???
        public int PrevoznikId {  get; set; }
        public Prevoznik? Prevoznik { get; set; }//navigaciono svojstvo???
        public DateTime Datum { get; set; } = DateTime.Now;
        public string BrojOtpremnice { get; set; } = "";
        public string Vozac { get; set; } = "";
        public int KolicinaOtpremnica {  get; set; }
        public int KolicinaIzmerena {  get; set; }
    }
}
