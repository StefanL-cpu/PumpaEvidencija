namespace PumpaEvidencija.Models
{
    public class Rezervoar
    {
        public int Id { get; set; }
        public int PumpaId {  get; set; }
        public Pumpa? Pumpa { get; set; }//navigaciono svojstvo???
        public string Oznaka { get; set; } = "";
        public string Gorivo { get; set; } = "";
        public int Kapacitet {  get; set; }
    }
}
