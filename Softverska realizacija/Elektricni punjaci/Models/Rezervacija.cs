using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Elektricni_punjaci.Models
{
    public class Rezervacija
    {
        public Int32 RezervacijaId { get; set; }
        public Int32 PunjacId { get; set; }
        public DateTime RezervisanoOd { get; set; } = DateTime.Now;
        public DateTime RezervisanoDo { get; set; } = DateTime.Now;

        public Rezervacija() { }

        public Rezervacija(int rezervacijaId, int punjacId, DateTime rezervisanoOd, DateTime rezervisanoDo)
        {
            RezervacijaId = rezervacijaId;
            PunjacId = punjacId;
            RezervisanoOd = rezervisanoOd;
            RezervisanoDo = rezervisanoDo;
        }
    }
}