using Crea_la_tua_flotta;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Veicolo> flotta = new List<Veicolo>
        {
            new Auto { Nome = "Auto1", NumeroPorte = 4 },
            new Bicicletta { Nome = "Bici1", Id = "B001", Disponibile = true },
            new Monopattino { Nome = "Mono1", Id = "M001", Disponibile = false },
            new Drone { Nome = "Drone1", QuotaMassima = 100 },
            new Moto { Nome = "Moto1", Cavalli = 120 }
        };

        foreach (var veicolo in flotta)
        {
            veicolo.Accendi();
            veicolo.MostraInfo();

            if (veicolo is IVolante volante)
            {
                volante.Decolla();
            }

            var condivisibile = veicolo as ICondivisibile;
            if (condivisibile != null)
            {
                Console.WriteLine($"Id: {condivisibile.Id}, Disponibile: {condivisibile.Disponibile}");
            }

            if (veicolo is Moto moto)
            {
                moto.Impennata();
            }

            Console.WriteLine();
        }
    }
}
