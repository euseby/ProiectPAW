using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectLicitatii
{
    [Serializable]
    public class Candidat
    {
        public string CNP { get; set; }
        public string Nume { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }
        public string Adresa { get; set; }
        public Candidat(string cnp , string nume, string email, string telefon, string adresa)
        {
            CNP = cnp;
            Nume = nume;
            Email = email;
            Telefon = telefon;
            Adresa = adresa;
        }
        public override string ToString()
        {
            return "Nume: " + Nume + " - Telefon: " + Telefon;
        }

    }
}
