using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Elektricni_punjaci.Models
{
    public class Vozac : Korisnik
    {
        public Int32 vozacID { get; set; }
        public Int32 voziloID { get; set; }
        public string emailKorisnika { get; set; }

        public Vozac() { }
        public Vozac(int vozacID, int voziloID, string emailKorisnika)
        {
            this.vozacID = vozacID;
            this.voziloID = voziloID;
            this.emailKorisnika = emailKorisnika;
        }
    }
}