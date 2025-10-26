using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Reflection;
using System.Globalization;

namespace Elektricni_punjaci.Models
{
    internal class Baza
    {
        private static readonly object zakljucajResurs = new object();

        // Web.config
        static string myCon = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        #region Da li u bazi vec postoji ovaj imejl
        public static Korisnik DaLiKorisnikPostoji(string email, string lozinka)
        {
            lock (zakljucajResurs)
            {
                Korisnik k = new Korisnik();

                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = "SELECT * FROM SoftverskaRealizacija.dbo.Korisnik WHERE Email=@Email";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@Email", email);

                        connection.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string id = dr[0].ToString();
                                k.KorisnickoIme = dr[1].ToString();
                                k.Email = dr[2].ToString();
                                k.Lozinka = dr[3].ToString();
                                k.Ime = dr[4].ToString();
                                k.Prezime = dr[5].ToString();
                                k.DatumRodjenja = DateTime.ParseExact(dr[6].ToString(), "dd/MM/yyyy", null);
                                k.Adresa = dr[7].ToString();
                                k.TipKorisnika = (KorisnikType)Enum.Parse(typeof(KorisnikType), dr[8].ToString());
                            }
                        }
                        connection.Close();

                        return k;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }

                        Console.WriteLine(ex.Message);
                        return k;
                    }
                }
            }
        }
        #endregion

        #region Dodaj korisnika
        public static bool DodajKorisnika(Korisnik korisnik)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = $"INSERT INTO SoftverskaRealizacija.dbo.Korisnik(KorisnickoIme,Email,Lozinka,Ime,Prezime,DatumRodjenja,Adresa,TipKorisnika) VALUES (@KorisnickoIme,@Email,@Lozinka,@Ime,@Prezime,@DatumRodjenja,@Adresa,@TipKorisnika)";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@KorisnickoIme", korisnik.KorisnickoIme);
                        cmd.Parameters.AddWithValue("@Email", korisnik.Email);
                        cmd.Parameters.AddWithValue("@Lozinka", korisnik.Lozinka);
                        cmd.Parameters.AddWithValue("@Ime", korisnik.Ime);
                        cmd.Parameters.AddWithValue("@Prezime", korisnik.Prezime);
                        cmd.Parameters.AddWithValue("@DatumRodjenja", korisnik.DatumRodjenja.ToString("dd/MM/yyyy"));
                        cmd.Parameters.AddWithValue("@Adresa", korisnik.Adresa);
                        cmd.Parameters.AddWithValue("@TipKorisnika", korisnik.TipKorisnika.ToString());

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }

                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Prijava
        public static Korisnik Prijava(string korisnickoIme, string lozinka)
        {
            lock (zakljucajResurs)
            {
                Korisnik k = new Korisnik();

                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = "SELECT * FROM SoftverskaRealizacija.dbo.Korisnik WHERE KorisnickoIme=@KorisnickoIme AND Lozinka=@Lozinka";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@KorisnickoIme", korisnickoIme);
                        cmd.Parameters.AddWithValue("@Lozinka", lozinka);

                        connection.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {

                                string id = dr[0].ToString();
                                k.KorisnickoIme = dr[1].ToString();
                                k.Email = dr[2].ToString();
                                //    Nije bezbedno drzati sadrzaj lozinke u sesiji
                                //    k.Lozinka = dr[3].ToString();
                                k.Ime = dr[4].ToString();
                                k.Prezime = dr[5].ToString();
                                k.DatumRodjenja = DateTime.ParseExact(dr[6].ToString(), "dd/MM/yyyy", null);
                                k.Adresa = dr[7].ToString();
                                k.TipKorisnika = (KorisnikType)Enum.Parse(typeof(KorisnikType), dr[8].ToString());
                            }
                        }
                        connection.Close();

                        return k;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return k;
                    }
                }
            }
        }
        #endregion

        #region Prikaz svih korisnika(vozaca)
        public static List<Vozac> PrikazVozaca()
        {
            List<Vozac> vozaci = new List<Vozac>();

            using (SqlConnection connection = new SqlConnection(myCon))
            {
                try
                {
                    string komanda = "SELECT k.KorisnickoIme, k.Email, k.Ime, k.Prezime, k.DatumRodjenja, k.Adresa, " +
                        "v.VozacID AS VozacID, v.VoziloID AS VoziloID " +
                        "FROM SoftverskaRealizacija.dbo.Korisnik AS k " +
                        "LEFT JOIN SoftverskaRealizacija.dbo.Vozac AS v " +
                        "ON k.Email = v.EmailKorisnika";

                    SqlCommand cmd = new SqlCommand(komanda, connection);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Vozac k = new Vozac();

                            k.KorisnickoIme = dr["KorisnickoIme"].ToString();
                            k.Email = dr["Email"].ToString();
                            k.Ime = dr["Ime"].ToString();
                            k.Prezime = dr["Prezime"].ToString();
                            k.DatumRodjenja = DateTime.Parse(dr["DatumRodjenja"].ToString());
                            k.Adresa = dr["Adresa"].ToString();

                            try
                            {
                                k.vozacID = dr["VozacID"] != DBNull.Value ? Convert.ToInt32(dr["VozacID"]) : 0;
                                k.voziloID = dr["VoziloID"] != DBNull.Value ? Convert.ToInt32(dr["VoziloID"]) : 0;
                            }
                            catch
                            {
                                k.vozacID = 0;
                                k.voziloID = 0;
                            }

                            vozaci.Add(k);
                        }
                    }
                    connection.Close();

                    return vozaci;
                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    Console.WriteLine(ex.Message);

                    return vozaci;
                }
            }
        }
        #endregion

        #region Prikaz svih vozila
        public static List<Vozilo> PrikazVozila()
        {
            List<Vozilo> vozila = new List<Vozilo>();

            using (SqlConnection connection = new SqlConnection(myCon))
            {
                try
                {
                    string komanda = "SELECT * FROM SoftverskaRealizacija.dbo.Vozilo";

                    SqlCommand cmd = new SqlCommand(komanda, connection);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Vozilo v = new Vozilo();

                            v.voziloID = Int32.Parse(dr[0].ToString());
                            v.boja = dr[1].ToString();
                            v.procenatBaterije = Int32.Parse(dr[2].ToString());
                            v.tipAutomobila = dr[3].ToString();
                            v.kapacitetBaterije = Int32.Parse(dr[4].ToString());

                            vozila.Add(v);
                        }
                    }
                    connection.Close();

                    return vozila;
                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    Console.WriteLine(ex.Message);

                    return vozila;
                }
            }
        }
        #endregion

        #region Prikaz svih punjaca
        public static List<Punjac> PrikazPunjaca()
        {
            List<Punjac> punjaci = new List<Punjac>();

            using (SqlConnection connection = new SqlConnection(myCon))
            {
                try
                {
                    string komanda = "SELECT * FROM SoftverskaRealizacija.dbo.Punjac";

                    SqlCommand cmd = new SqlCommand(komanda, connection);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Punjac p = new Punjac();

                            p.punjacID = Int32.Parse(dr[0].ToString());
                            p.voziloID = Int32.Parse(dr[1].ToString());
                            p.status = dr[2].ToString();
                            p.lokacijaX = float.Parse(dr[3].ToString());
                            p.lokacijaY = float.Parse(dr[4].ToString());
                            p.snaga = Int32.Parse(dr[5].ToString());

                            punjaci.Add(p);
                        }
                    }
                    connection.Close();

                    return punjaci;
                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    Console.WriteLine(ex.Message);

                    return punjaci;
                }
            }
        }
        #endregion

        #region Prikaz svih komentara
        public static List<Komentar> PrikazKomentara()
        {
            List<Komentar> komentari = new List<Komentar>();

            using (SqlConnection connection = new SqlConnection(myCon))
            {
                try
                {
                    string komanda = "SELECT * FROM SoftverskaRealizacija.dbo.Komentar";

                    SqlCommand cmd = new SqlCommand(komanda, connection);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Komentar k = new Komentar();

                            k.KomentarId = Int32.Parse(dr[0].ToString());
                            k.KorisnickoIme = dr[1].ToString();
                            k.PunjacId = Int32.Parse(dr[2].ToString());
                            k.KorisnickiKomentar = dr[3].ToString();

                            //k.Datum = DateTime.Parse(dr[4].ToString());
                            
                            string datumString = dr[4].ToString();
                            string format = "dd.MM.yyyy"; // primer formata
                            CultureInfo provider = CultureInfo.InvariantCulture;

                            if (DateTime.TryParseExact(datumString, format, provider, DateTimeStyles.None, out DateTime parsedDatum))
                            {
                                k.Datum = parsedDatum;
                            }
                            else
                            {
                                k.Datum = DateTime.Now;
                            }

                            komentari.Add(k);
                        }
                    }
                    connection.Close();

                    return komentari;
                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    Console.WriteLine(ex.Message);

                    return komentari;
                }
            }
        }      
        #endregion

        #region Dodaj punjac
        public static bool DodajPunjac(Punjac p)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = @"INSERT INTO SoftverskaRealizacija.dbo.Punjac 
                                (VoziloID, Status, LokacijaX, LokacijaY, Snaga) 
                                VALUES (@VoziloID, @Status, @LokacijaX, @LokacijaY, @Snaga)";

                        using (SqlCommand cmd = new SqlCommand(komanda, connection))
                        {
                            cmd.Parameters.AddWithValue("@VoziloID", p.voziloID);
                            cmd.Parameters.AddWithValue("@Status", p.status);
                            cmd.Parameters.AddWithValue("@LokacijaX", p.lokacijaX);
                            cmd.Parameters.AddWithValue("@LokacijaY", p.lokacijaY);
                            cmd.Parameters.AddWithValue("@Snaga", p.snaga);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            connection.Close();
                        }

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Obrisi punjac
        public static bool ObrisiPunjac(Int32 punjacID)
        {
            lock (zakljucajResurs)
            {
                Punjac p = new Punjac();

                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = "DELETE FROM SoftverskaRealizacija.dbo.Punjac WHERE PunjacID=@PunjacID";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacID", punjacID);

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Izmeni punjac
        public static bool IzmeniPunjac(Punjac punjac)
        {
            lock (zakljucajResurs)
            {
                Punjac p = new Punjac();

                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = "UPDATE SoftverskaRealizacija.dbo.Punjac SET Status=@Status, LokacijaX=@LokacijaX, LokacijaY=@LokacijaY, Snaga=@Snaga WHERE PunjacID=@PunjacID";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacID", punjac.punjacID);
                        cmd.Parameters.AddWithValue("@Status", punjac.status);
                        cmd.Parameters.AddWithValue("@LokacijaX", punjac.lokacijaX);
                        cmd.Parameters.AddWithValue("@LokacijaY", punjac.lokacijaY);
                        cmd.Parameters.AddWithValue("@Snaga", punjac.snaga);

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Ostavi komentar
        public static bool OstaviKomentar(string korisnickoIme, Int32 punjacID, string komentar)
        {
            lock (zakljucajResurs)
            {
                Punjac p = new Punjac();

                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = $"INSERT INTO SoftverskaRealizacija.dbo.Komentar(KorisnickoIme, PunjacID, KorisnickiKomentar, Datum) VALUES (@KorisnickoIme, @PunjacID, @KorisnickiKomentar, @Datum)";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@KorisnickoIme", korisnickoIme);
                        cmd.Parameters.AddWithValue("@PunjacID", punjacID);
                        cmd.Parameters.AddWithValue("@KorisnickiKomentar", komentar);
                        cmd.Parameters.AddWithValue("@Datum", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Rezervisi punjac
        public static bool RezervisiPunjac(Int32 punjacID, DateTime vremeOd, DateTime vremeDo)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = $"INSERT INTO SoftverskaRealizacija.dbo.RezervacijaPunjaca(PunjacID, RezervisanoOd, RezervisanoDo) VALUES (@PunjacID, @RezervisanoOd, @RezervisanoDo)";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacId", punjacID);
                        cmd.Parameters.AddWithValue("@RezervisanoOd", vremeOd.ToString("dd/MM/yyyy HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@RezervisanoDo", vremeDo.ToString("dd/MM/yyyy HH:mm:ss"));

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }

        public static bool AzurirajPunjac(Int32 punjacID, Int32 voziloID)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = $"UPDATE SoftverskaRealizacija.dbo.Punjac SET Status = 'REZERVISAN', VoziloID = @VoziloID " +
                            $" WHERE PunjacID = @PunjacID;";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacID", punjacID);
                        cmd.Parameters.AddWithValue("@VoziloID", voziloID);

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Pronadji vozilo vozaca
        public static Int32 PronadjiVoziloVozaca(string EmailKorisnika)
        {
            using (SqlConnection connection = new SqlConnection(myCon))
            {
                try
                {
                    string komanda = "SELECT VoziloID FROM Vozac WHERE EmailKorisnika = @EmailKorisnika";

                    SqlCommand cmd = new SqlCommand(komanda, connection);

                    cmd.Parameters.AddWithValue("@EmailKorisnika", EmailKorisnika);

                    connection.Open();

                    object rezultat = cmd.ExecuteScalar();

                    if (rezultat != null && rezultat != DBNull.Value)
                    {
                        connection.Close();
                        return Convert.ToInt32(rezultat);
                    }
                    else
                    {
                        connection.Close();
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    Console.WriteLine(ex.Message);

                    return 0;
                }
            }
        }
        #endregion

        #region Provera rezervacije pri prikljucenju
        public static bool ProveraRezervacije(Int32 punjacID,Int32 voziloID, string email)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        // SELECT COUNT jer ce rezultat biti 0 ako ne postoji, a samo select bi vratio gresku
                        string komanda = $"SELECT COUNT(*) FROM SoftverskaRealizacija.dbo.Punjac p" +
                            $" INNER JOIN SoftverskaRealizacija.dbo.Vozac v ON p.VoziloID = v.VoziloID" +
                            $" INNER JOIN SoftverskaRealizacija.dbo.Korisnik k ON v.EmailKorisnika = k.Email " +
                            $"WHERE p.PunjacID = @PunjacID " +
                            $"AND p.VoziloID = @VoziloID " +
                            $"AND k.Email = @Email";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacID", punjacID);
                        cmd.Parameters.AddWithValue("@VoziloID", voziloID);
                        cmd.Parameters.AddWithValue("@Email", email);

                        connection.Open();

                        int broj = (int)cmd.ExecuteScalar(); // COUNT(*)

                        return broj > 0; // true ako postoji, false ako ne postoji
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Prikljuci na punjenje
        public static bool PrikljuciNaPunjenje(Int32 PunjacID, Int32 VoziloID)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        // Da li je punjac slobodan i da li je baterija manja od 100%
                        string komanda = $"UPDATE SoftverskaRealizacija.dbo.Punjac SET Status = 'ZAUZET' " +
                            $" FROM SoftverskaRealizacija.dbo.Punjac" +
                            $" FULL OUTER JOIN SoftverskaRealizacija.dbo.Vozilo ON Punjac.VoziloID = @VoziloID" +
                            $" WHERE SoftverskaRealizacija.dbo.Punjac.PunjacID = @PunjacID" +
                            $" AND Vozilo.KapacitetBaterije <100; ";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacID", PunjacID);
                        cmd.Parameters.AddWithValue("@VoziloID", VoziloID);

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Uspesno napunjena baterija - Postaje SLOBODAN, procenat 100%
        public static bool UspesnoNapunjenaBaterija(Int32 punjacID)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = "UPDATE SoftverskaRealizacija.dbo.Punjac SET Status=@Status WHERE PunjacID=@PunjacID";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@PunjacID", punjacID);
                        cmd.Parameters.AddWithValue("@Status", "SLOBODAN");

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }

        public static bool PromenaProcentaBaterije(Int32 voziloID)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = "UPDATE SoftverskaRealizacija.dbo.Vozilo SET ProcenatBaterije=@ProcenatBaterije " +
                            "WHERE VoziloID=@VoziloID";

                        SqlCommand cmd = new SqlCommand(komanda, connection);

                        cmd.Parameters.AddWithValue("@VoziloID", voziloID);
                        cmd.Parameters.AddWithValue("@ProcenatBaterije", 100);

                        connection.Open();

                        cmd.ExecuteNonQuery();

                        connection.Close();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

        #region Dodaj vozilo
        public static Int32 UpisiVozilo(string boja, Int32 procenatBaterije, string tipAutomobila, Int32 kapacitetBaterije)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = @"INSERT INTO SoftverskaRealizacija.dbo.Vozilo 
                                (Boja, ProcenatBaterije, TipAutomobila, KapacitetBaterije) 
                                VALUES (@Boja, @ProcenatBaterije, @TipAutomobila, @KapacitetBaterije)
                                SELECT CAST(SCOPE_IDENTITY() AS INT)"; // izvlacim voziloID

                        using (SqlCommand cmd = new SqlCommand(komanda, connection))
                        {
                            cmd.Parameters.AddWithValue("@Boja", boja);
                            cmd.Parameters.AddWithValue("@ProcenatBaterije", procenatBaterije);
                            cmd.Parameters.AddWithValue("@TipAutomobila", tipAutomobila);
                            cmd.Parameters.AddWithValue("@KapacitetBaterije", kapacitetBaterije);

                            connection.Open();
                            int noviID = (int)cmd.ExecuteScalar();
                            connection.Close();

                            return noviID; // vraća VoziloID
                        }
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return 0;
                    }
                }
            }
        }

        public static bool UpisiVozaca(Int32 voziloID, string email)
        {
            lock (zakljucajResurs)
            {
                using (SqlConnection connection = new SqlConnection(myCon))
                {
                    try
                    {
                        string komanda = @"INSERT INTO SoftverskaRealizacija.dbo.Vozac 
                                (VoziloID, EmailKorisnika) 
                                VALUES (@VoziloID, @EmailKorisnika)";

                        using (SqlCommand cmd = new SqlCommand(komanda, connection))
                        {
                            cmd.Parameters.AddWithValue("@VoziloID", voziloID);
                            cmd.Parameters.AddWithValue("@EmailKorisnika", email);

                            connection.Open();

                            cmd.ExecuteNonQuery();

                            connection.Close();

                            return true;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                        Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }
        }
        #endregion

    }
}