using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crea_la_tua_flotta
{
    public class Monopattino : Veicolo, ICondivisibile
    {
        public string Id { get; set; }
        public bool Disponibile { get; set; }

        public override void MostraInfo()
        {
            System.Console.WriteLine($"Monopattino: {Nome}, Id: {Id}, Disponibile: {Disponibile}, Acceso: {Acceso}");
        }
    }

}
