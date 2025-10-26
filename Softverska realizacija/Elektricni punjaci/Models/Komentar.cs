using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Elektricni_punjaci.Models
{
    public class Komentar
    {
        public Int32 KomentarId { get; set; }
        public string KorisnickoIme { get; set; }
        public Int32 PunjacId { get; set; }
        public string KorisnickiKomentar { get; set; }
        public DateTime Datum { get; set; } = DateTime.Now;

        public Komentar() { }
        public Komentar(Int32 komentarId, string korisnickoIme, Int32 punjacId, string korisnickiKomentar, DateTime datum)
        {
            KomentarId = komentarId;
            KorisnickoIme = korisnickoIme;
            PunjacId = punjacId;
            KorisnickiKomentar = korisnickiKomentar;
            Datum = datum;
        }
    }
}