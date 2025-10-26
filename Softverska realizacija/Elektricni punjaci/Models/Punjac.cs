using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Elektricni_punjaci.Models
{
    public class Punjac
    {
        public Int32 punjacID { get; set; }
        public Int32 voziloID { get; set; }
        public string status { get; set; }
        public float lokacijaX { get; set; }
        public float lokacijaY { get; set; }
        public Int32 snaga {  get; set; }

        public Punjac() { }

        public Punjac(Int32 punjacID, Int32 voziloID, string status, float lokacijaX, float lokacijaY, Int32 snaga)
        {
            this.punjacID = punjacID;
            this.voziloID = voziloID;
            this.status = status;
            this.lokacijaX = lokacijaX;
            this.lokacijaY = lokacijaY;
            this.snaga = snaga;
        }
    }
}