using System;
using System.Collections.Generic;

namespace The_ancient_s_wizard_dungeon
{
    public class Drop
    {
        public string Nombre { get; private set; }
        public int Cantidad { get; private set; }
        public float Chance { get; private set; }

        public Drop(string nombre, int cantidad, float chance)
        {
            Nombre = nombre;
            Cantidad = cantidad;
            Chance = chance;
        }
    }
    public class Drops
    {
        private List<Drop> _dropsDisponibles = new List<Drop>();
    

        private Random _random = new Random();

        public Drops()
        {
            _dropsDisponibles.Add(new Drop("Corazon", 1, 0.20f));
            // _dropsDisponibles.Add(new Drop("Bomba", 1, 0.15f));
            //  _dropsDisponibles.Add(new Drop("Moneda", 5, 0.30f));
        }



        public Drop ObtenerDrop()
        {
            float resultado = (float)_random.NextDouble();

            float probabilidadAcumulada = 0f;

            foreach (Drop drop in _dropsDisponibles)
            {
                //va ir acumulando probabilidades para darte lo mejor posible en cuanto a chances
                probabilidadAcumulada += drop.Chance;

                if (resultado < probabilidadAcumulada)
                {
                    return drop;
                }
            }

            return null;
        }

    }

}
