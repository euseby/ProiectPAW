using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectLicitatii
{
    [Serializable]
    public class Licitatie
    {
        public int Id { get; set; }
        public string ObiectLicitat { get; set; }
        public double PretPornire { get; set; }
        public DateTime DataExpirare { get; set; }
        public string Descriere { get; set; }
        public Licitatie(int id , string obiect , double pret , DateTime dataExpirare, string descriere) 
        {
            Id = id;
            ObiectLicitat = obiect;
            PretPornire = pret;
            DataExpirare = dataExpirare;
            Descriere = descriere;
        }
        public override string ToString()
        {
            return "ID: " + Id + " - Obiect: " + ObiectLicitat + " (Pornire: " + PretPornire + " RON)";
        }
    }
}
