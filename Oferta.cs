using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectLicitatii
{
    public class Oferta : IComparable<Oferta>
    {
        public Licitatie LicitatieTarget { get; set; }
        public Candidat Ofertant { get; set; }
        public double ValoareOferita { get; set; }
        public DateTime DataOferta { get; set; }
        public string StatusSelectie { get; set; } //"In Asteptare", "Castigatoare", "Respinsa"
        public Oferta(Licitatie licitatie, Candidat ofertant, double valoare, string status)
        {
            LicitatieTarget = licitatie;
            Ofertant = ofertant;
            ValoareOferita = valoare;
            DataOferta = DateTime.Now; 
            StatusSelectie = status;
        }
        public int CompareTo(Oferta other)
        {
            if (other == null) return 1;
            // Sortam descrescător pt ca ofertele cu val mare sa fie primele;
            return other.ValoareOferita.CompareTo(this.ValoareOferita);
        }
        public override string ToString()
        {
            return "Ofertant: " + Ofertant.Nume + " - Suma: " + ValoareOferita + " RON (Status: " + StatusSelectie + ")";
        }
    }
}
