using Microsoft.Xna.Framework;

namespace The_ancient_s_wizard_dungeon
{
    public class DropEnMapa
    {
        public Drop Drop { get; private set; }
        public Vector2 Posicion { get; private set; }

        public DropEnMapa(Drop drop, Vector2 posicion)
        {
            Drop = drop;
            Posicion = posicion;
        }
    }
}