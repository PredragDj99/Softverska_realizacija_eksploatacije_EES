using Elektricni_punjaci.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rotativa;
using Microsoft.Ajax.Utilities;

namespace Elektricni_punjaci.Controllers
{
    public class AdminController : Controller
    {
        List<Vozac> vozaci = Baza.PrikazVozaca();
        List<Vozilo> vozila = Baza.PrikazVozila(); //trebam da izvucem vozacID i onda proverim ove gde se poklapaju
        List<Punjac> punjaci = Baza.PrikazPunjaca();
        List<Komentar> komentari = Baza.PrikazKomentara();

        // GET: Admin
        public ActionResult Index()
        {
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.vozaci = vozaci;
            ViewBag.vozila = vozila;

            return View();
        }

        #region Stranica sa punjacima
        public ActionResult PunjaciAkcija()
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            ViewBag.punjaci = punjaci;

            return View("Punjaci");
        }
        #endregion

        #region Dobavljanje PDF-a sa podacima o punjacima
        public ActionResult DobaviPDF()
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            var podaci = Baza.PrikazPunjaca();

            ViewBag.punjaci = punjaci;
            return new ViewAsPdf("ZaPDF", podaci)
            {
                FileName = "Punjaci.pdf"
            };
        }
        #endregion

        #region Dodaj punjac
        [HttpGet]
        public ActionResult DodajPunjac()
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            return View("DodajPunjac");
        }

        [HttpPost]
        public ActionResult PotvrdiDodavanje(Punjac p)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            ViewBag.punjacID = p.punjacID;
            ViewBag.voziloID = p.voziloID;
            ViewBag.status = p.status;
            ViewBag.lokacijaX = p.lokacijaX;
            ViewBag.lokacijaY = p.lokacijaY;
            ViewBag.snaga = p.snaga;

            bool dodajPunjac = Baza.DodajPunjac(p);

            if (dodajPunjac)
            {
                ViewBag.uspesno = "Uspesno dodat";
            }
            else
            {
                ViewBag.uspesno = "Punjac nije dodat";
            }

            return View("DodajPunjac");
        }
        #endregion

        #region Obrisi punjac
        [HttpPost]
        public ActionResult ObrisiPunjac(Int32 id)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            bool uspesnoObrisan = Baza.ObrisiPunjac(id);

            if (uspesnoObrisan)
            {
                var punjacZaBrisanje = punjaci.FirstOrDefault(p => p.punjacID == id);
                if (punjacZaBrisanje != null)
                {
                    punjaci.Remove(punjacZaBrisanje);
                }
            }

            return RedirectToAction("PunjaciAkcija"); //Radi redirect da bi se odradio refresh jer ovako ponovo salje http zahtev
        }

        #endregion

        
        #region Izmeni punjac
        [HttpPost]
        public ActionResult IzmeniPunjac(Int32 punjacID, Int32 voziloID, string status, string lokacijaX, string lokacijaY, Int32 snaga)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            ViewBag.punjacID = punjacID;
            ViewBag.voziloID = voziloID;
            ViewBag.status = status;
            ViewBag.lokacijaX = lokacijaX;
            ViewBag.lokacijaY = lokacijaY;
            ViewBag.snaga = snaga;

            return View("IzmeniPunjac");
        }

        [HttpPost]
        public ActionResult PotvrdiIzmenu(Punjac p)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            ViewBag.punjacID = p.punjacID;
            ViewBag.voziloID = p.voziloID;
            ViewBag.status = p.status;
            ViewBag.lokacijaX = p.lokacijaX;
            ViewBag.lokacijaY = p.lokacijaY;
            ViewBag.snaga = p.snaga;

            bool uspesnoIzmenjen = Baza.IzmeniPunjac(p);

            if (uspesnoIzmenjen) {
                ViewBag.uspesno = "Uspesno izmenjeno";
            }
            else
            {
                ViewBag.uspesno = "Promena nije zabelezena u bazi";
            }
            return View("IzmeniPunjac");
        }
        #endregion

        #region Vidi komentare
        [HttpPost]
        public ActionResult PrikazKomentara(Int32 punjacID)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            List<Komentar> sviKomentari = Baza.PrikazKomentara();

            var odgovarajuciPunjac = sviKomentari.Where(k => k.PunjacId == punjacID).ToList();
            ViewBag.komentari = odgovarajuciPunjac;

            return View("PrikazKomentara");
        }
        #endregion

        #region Stranica sa vozacima i vozilima
        public ActionResult VozaciAkcija()
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            ViewBag.vozaci = vozaci;
            ViewBag.vozila = vozila;

            return View("Index");
        }

        public ActionResult PrikazVozila(string email)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "ADMINISTRATOR")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            // Filtriraj po email-u
            var filtriraniVozaci = vozaci.Where(v => v.Email == email).ToList();

            ViewBag.filtriraniVozaci = filtriraniVozaci;
            ViewBag.vozila = vozila;

            return View("PrikazVozila");
        }
        #endregion


        #region Log out
        public ActionResult LogOut()
        {
            Session["user"] = null;

            return RedirectToAction("Index", "Home");
        }
        #endregion

    }
}