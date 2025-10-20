using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crea_la_tua_flotta
{
    public class Auto : Veicolo
    {
        public int NumeroPorte { get; set; }

        public override void MostraInfo()
        {
            System.Console.WriteLine($"Auto: {Nome}, Porte: {NumeroPorte}, Acceso: {Acceso}");
        }
    }

}
