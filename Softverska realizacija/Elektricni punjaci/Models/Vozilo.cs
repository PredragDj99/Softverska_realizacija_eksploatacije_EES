using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Elektricni_punjaci.Models
{
    public class Vozilo
    {
        public int voziloID { get; set; }
        public string boja {  get; set; }
        public int procenatBaterije { get; set; }
        public string tipAutomobila { get; set; }
        public int kapacitetBaterije { get; set; }

        public Vozilo() { }

        public Vozilo(int voziloID, string boja, int procenatBaterije, string tipAutomobila, int kapacitetBaterije)
        {
            this.voziloID = voziloID;
            this.boja = boja;
            this.procenatBaterije = procenatBaterije;
            this.tipAutomobila = tipAutomobila;
            this.kapacitetBaterije = kapacitetBaterije;
        }

    }
}