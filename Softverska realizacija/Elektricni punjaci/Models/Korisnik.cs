using System;
using System.ComponentModel.DataAnnotations;

namespace Elektricni_punjaci.Models
{
    public class Korisnik
    {
        [Required]
        public string KorisnickoIme { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Lozinka { get; set; }
        [Required]
        public string PotvrdaLozinke { get; set; }
        [Required]
        public string Ime { get; set; }
        [Required]
        public string Prezime { get; set; }
        [Required]
        public DateTime DatumRodjenja { get; set; }
        [Required]
        public string Adresa { get; set; }

        public KorisnikType TipKorisnika { get; set; }
        public Korisnik()
        {

        }

        public Korisnik(string korisnickoIme, string email, string lozinka, string potvrdaLozinke, string ime, string prezime, DateTime datumRodjenja, string adresa, KorisnikType tipKorisnika)
        {
            KorisnickoIme = korisnickoIme;
            Email = email;
            Lozinka = lozinka;
            PotvrdaLozinke = potvrdaLozinke;
            Ime = ime;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
            Adresa = adresa;
            TipKorisnika = tipKorisnika;
        }
    }
}