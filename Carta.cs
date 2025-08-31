using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoTruco
{
    public class Carta
    {
        public enum Palo
        {
            Espada,
            Bastos,
            Oros,
            Copas
        }

        public int Valor { get; set; } // valor del 1 al 7,10,11,12
        public Palo PaloCarta { get; set; } // llamamos al enum Palo

        public Carta(int valor, Palo palo)
        {
            int[] valoresCartas = { 1, 2, 3, 4, 5, 6, 7, 10, 11, 12 };

            if (!valoresCartas.Contains(valor))
                throw new ArgumentException("Valor de carta inválido");

            Valor = valor;
            PaloCarta = palo;
        }
    }
}

