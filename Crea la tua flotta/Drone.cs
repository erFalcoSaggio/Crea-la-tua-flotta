using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crea_la_tua_flotta
{
    public class Drone : Veicolo, IVolante
    {
        public int QuotaMassima { get; set; }

        public void Decolla()
        {
            System.Console.WriteLine($"Drone {Nome} sta decollando fino a {QuotaMassima} metri.");
        }

        public override void MostraInfo()
        {
            System.Console.WriteLine($"Drone: {Nome}, Quota Massima: {QuotaMassima}, Acceso: {Acceso}");
        }
    }

}
