using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crea_la_tua_flotta
{
    public class Moto : Veicolo
    {
        public int Cavalli { get; set; }

        public void Impennata()
        {
            System.Console.WriteLine($"Moto {Nome} fa un'impennata con {Cavalli} CV!");
        }

        public override void MostraInfo()
        {
            System.Console.WriteLine($"Moto: {Nome}, Cavalli: {Cavalli}, Acceso: {Acceso}");
        }
    }

}
