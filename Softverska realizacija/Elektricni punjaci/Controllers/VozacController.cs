using Elektricni_punjaci.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Elektricni_punjaci.Controllers
{
    public class VozacController : Controller
    {
        List<Punjac> punjaci = Baza.PrikazPunjaca();

        // GET: Vozac
        public ActionResult Index()
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "VOZAC")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            ViewBag.punjaci = punjaci;

            return View(punjaci); // Saljem model kako bi mapa mogla da se ucita
        }

        #region Ostavi komentar
        public ActionResult OstaviKomentar(Int32 punjacID, string komentar)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "VOZAC")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            bool uspesno = Baza.OstaviKomentar(user.KorisnickoIme, punjacID, komentar);

            if (uspesno)
            {
                ViewBag.komentar = "Komentar uspesno poslat!";
            }
            else
            {
                ViewBag.komentar = "Komentar nije poslat!";
            }

            ViewBag.punjaci = punjaci;

            return View("Index");
        }
        #endregion

        #region Prikljuci se na punjac
        public ActionResult PrikljuciSeNaPunjac(Int32 punjacID, Int32 voziloID, string status)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "VOZAC")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            // Samo manje od 100% mogu da se pune. Sredjeno u Baza.cs pri upitu

            // Na rezervisan moze da se prikljuci samo onaj koji ga je rezervisao
            // Nemoguce je prikljuciti se ako je punjac zauzet
            bool proveraRezervacije = true;
            if (status == "REZERVISAN")
            {
                proveraRezervacije = Baza.ProveraRezervacije(punjacID, voziloID, user.Email);
            }

            if (proveraRezervacije)
            {

                bool uspesno = Baza.PrikljuciNaPunjenje(punjacID, voziloID);

                if (uspesno)
                {
                    ViewBag.punjenje = "Punjenje zapoceto!";
                    // status ide na zauzet, automatski se disable dugme
                    // start pozadinskog Task-a, ne blokira korisnika
                    Task.Run(async () =>
                    {
                        await Task.Delay(15000);


                        // Procenat baterije ide na 100%
                        bool promenaProcenta = Baza.PromenaProcentaBaterije(voziloID);

                        //Punjac postaje SLOBODAN
                        bool uspesnoPunjenje = Baza.UspesnoNapunjenaBaterija(punjacID);
                    
                    if (uspesnoPunjenje && promenaProcenta)
                    {
                        ViewBag.punjenje = "Punjenje je zavrseno!";
                    }
                    });
                }
                else
                {
                    ViewBag.punjenje = "Nemoguce zapoceti punjenje jer je baterija napunjena!";
                }
            }
            else
            {
                ViewBag.punjenje = "Nemoguce zapoceti punjenje jer punjac rezervisao drugi korisnik!";
            }

            ViewBag.punjaci = punjaci;

            return View("Index");
        }
        #endregion

        #region Rezervisi punjac
        public ActionResult RezervisiPunjac(Int32 punjacId, DateTime VremeOd, DateTime VremeDo)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "VOZAC")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            //ZA ODREDJENO VREME UZ VALIDACIJU

            // Validacija je odradjena time sto se proverava sesija
            // Ne moze da rezervise u proslom vremenu ili vec zakazanom terminu

            var minimumVreme = DateTime.Now;
            var maksimumVreme = DateTime.Now.AddMinutes(30);

            if (VremeOd >= minimumVreme && VremeDo > maksimumVreme)
            {
                bool rezervacija = Baza.RezervisiPunjac(punjacId, VremeOd, VremeDo);

                if (rezervacija)
                {
                    ViewBag.rezervacija = "Punjac je uspesno rezervisan";

                    Int32 voziloID = Baza.PronadjiVoziloVozaca(user.Email);

                    bool azuriranje = Baza.AzurirajPunjac(punjacId, voziloID);
                }
                else
                {
                    ViewBag.rezervacija = "Punjac je u ovom terminu vec rezervisan";
                }
            }
            else
            {
                ViewBag.rezervacija = "Rezervacija moze biti realizovana samo u buducnosti u minimalnom periodu od 30min.";
            }

            List<Punjac> punjaci = Baza.PrikazPunjaca();
            ViewBag.punjaci = punjaci;

            return View("Index");
        }
        #endregion

        #region Dodavanje vozila
        public ActionResult DodajVozilo()
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "VOZAC")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            return View("DodavanjeVozila");
        }

        [HttpPost]
        public ActionResult DodajNovoVozilo(string boja, Int32 procenatBaterije, string tipAutomobila, Int32 kapacitetBaterije)
        {
            #region Provera sesije
            Korisnik user = (Korisnik)Session["user"];

            if (user == null || user.TipKorisnika.ToString() != "VOZAC")
            {
                return RedirectToAction("Index", "Home");
            }
            #endregion

            Int32 voziloID = Baza.UpisiVozilo(boja,procenatBaterije,tipAutomobila,kapacitetBaterije);

            if (voziloID == 0)
            {
                ViewBag.uspesno = "Greska pri upisu vozila!";
                return View("DodavanjeVozila");
            }

            bool upisiVozaca = Baza.UpisiVozaca(voziloID, user.Email);
            if (!upisiVozaca) 
            {
                ViewBag.uspesno = "Greska pri upisu vozaca!";
                return View("DodavanjeVozila");
            }

            ViewBag.uspesno = "Vozilo je uspesno dodato!";

            return View("DodavanjeVozila");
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