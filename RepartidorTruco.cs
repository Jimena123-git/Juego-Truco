using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoTruco
{
    public class RepartidorTruco
    {
        // mazo
        // repartir cartas 

        private List<Carta> mazo; //  // Atributo que guarda todas las cartas

        public RepartidorTruco()
        {
            mazo = new List<Carta>();   // Inicializa la lista que será el mazo
            InicializarMazo();
        }

        private void InicializarMazo()
        {
            int[] valoresCartas = { 1, 2, 3, 4, 5, 6, 7, 10, 11, 12 };
            Carta.Palo[] palos = { Carta.Palo.Espada, Carta.Palo.Bastos, Carta.Palo.Oros, Carta.Palo.Copas };

            for (int i = 0; i < palos.Length; i++) // primero va a recorre en los palos
            {
                for (int j =0; j < valoresCartas.Length; j++) // luego va a recorrer en los valores 
                {
                    mazo.Add(new Carta(valoresCartas[j], palos[i]));
                }
            }
        }

        public List<Carta> ObtenerMazo()
        {
            return mazo;
        }
        public List<List<Carta>> RepartirCartas(int cantidadJugadores)
        {
            if (cantidadJugadores * 3 + 1 > mazo.Count)
                throw new InvalidOperationException("No hay suficientes cartas para repartir a todos los jugadores");

            List<List<Carta>> cartasRepartidasPorJugador = new List<List<Carta>>();

            for (int i = 0; i < cantidadJugadores; i++)
            {
                List<Carta> Jugador = new List<Carta>();

                // Repartir 3 cartas por jugador
                for (int j = 0; j < 3; j++)
                {
                    Jugador.Add(mazo[0]);
                    mazo.RemoveAt(0);
                }

                cartasRepartidasPorJugador.Add(Jugador);
            }

            return cartasRepartidasPorJugador;
        }
        public Carta CartaMuestra()
        {
            if (mazo.Count == 0)
                throw new InvalidOperationException("No hay cartas para mostrar");

            Carta carta = mazo[0]; // toma la primera carta del mazo
            mazo.RemoveAt(0);      // la saca del mazo
            return carta;

        }
        public int CantidadCartasMazo()
        {
            return mazo.Count;
        }
        public void ReiniciarMazo()
        {
            mazo.Clear();
            InicializarMazo();
        }
    }
}
