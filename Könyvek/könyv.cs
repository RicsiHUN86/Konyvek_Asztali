using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Könyvek
{
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }

        public override string ToString()
        {
            return nev + ", " + kiadas_ev + ", " + orszag;
        }
    }

    public class Konyv
    {
        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        
        [JsonIgnore]
        public string Szerzokmutatas => string.Join(",", szerzok);

        [JsonIgnore]
        public string Kategoriakmutatas => string.Join(",", kategoriak);
        
        [JsonIgnore]
        public string? Kiadomutatas => kiado?.ToString();

        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
}