using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crea_la_tua_flotta
{
    public interface ICondivisibile
    {
        string Id { get; set; }
        bool Disponibile { get; set; }
    }

}
