using Elektricni_punjaci.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Elektricni_punjaci.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        #region Prijava
        [HttpPost]
        public ActionResult PrijaviSe(string korisnickoImePrijava, string lozinkaPrijava)
        {
            #region Validacija
            if (korisnickoImePrijava == "")
            {
                ViewBag.prijava = "Pogresno uneti podaci za prijavu!";
                return View("Registracija");
            }
            else if (lozinkaPrijava == "")
            {
                ViewBag.prijava = "Pogresno uneti podaci za prijavu!";
                return View("Registracija");
            }
            #endregion

            string kriptovanaLozinka = HashPassword(lozinkaPrijava);
            Korisnik prijavljenKorisnik = Baza.Prijava(korisnickoImePrijava, kriptovanaLozinka);

            if (prijavljenKorisnik.KorisnickoIme == korisnickoImePrijava)
            {
                Session["user"] = prijavljenKorisnik;

                if (prijavljenKorisnik.TipKorisnika.ToString() == "ADMINISTRATOR")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Vozac");
                }
            }
            else
            {
                ViewBag.prijava = "Pogresno uneti podaci za prijavu!";
                return View("Index");
            }
        }
        #endregion

        #region Registracija
        [HttpPost]
        public ActionResult RegistrujSe(Korisnik korisnik)
        {
            #region Validacija
            if (korisnik.KorisnickoIme == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.Email == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.Lozinka == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.PotvrdaLozinke == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.Prezime == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.Ime == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.Adresa == "")
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }
            else if (korisnik.DatumRodjenja.ToString().Contains("0001"))
            {
                ViewBag.uspesno = "Unesite sve podatke";
                return View("Index");
            }

            if (korisnik.Lozinka != korisnik.PotvrdaLozinke)
            {
                ViewBag.uspesno = "Lozinka i potvrda lozinke se ne poklapaju!";
                return View("Index");
            }
            if (korisnik.DatumRodjenja > DateTime.Now)
            {
                ViewBag.uspesno = "Ne mozete da se rodite u buducnosti :)";
                return View("Index");
            }
            #endregion

            #region Proveri da li u bazi postoji osoba sa istim imejlom. Ako ne postoji registruj korisnika.
            //Da li postoji registrovan korisnik sa ovim imejlom
            Korisnik k = Baza.DaLiKorisnikPostoji(korisnik.Email, korisnik.Lozinka);
            if (k.Email == null)
            {
                #region Enkriptovanje lozinke
                korisnik.Lozinka = HashPassword(korisnik.Lozinka);
                #endregion
                bool upis = Baza.DodajKorisnika(korisnik); // upis u bazu

                if (upis)
                {
                    ViewBag.uspesno = "Uspesno ste se registrovali!";
                }
                else
                {
                    ViewBag.uspesno = "Registracija nije uspela!";
                }
            }
            else
            {
                ViewBag.uspesno = "Vec postoji korisnik sa ovim imejlom. Registracija neuspesna!";
            }
            #endregion

            return View("Index"); //Ima i redirecttoaction
        }
        #endregion

        #region Enkriptuj lozinku
        public static string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Pretvaranje lozinke u niz bajtova
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Pretvaranje niza bajtova u string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        #endregion
    }
}