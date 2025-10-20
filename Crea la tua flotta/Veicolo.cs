using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crea_la_tua_flotta
{
    public abstract class Veicolo
    {
        public string Nome { get; set; }
        public bool Acceso { get; private set; }

        public void Accendi()
        {
            Acceso = true;
        }

        public void Spegni()
        {
            Acceso = false;
        }

        public abstract void MostraInfo();
    }

}
