using Microsoft.Xna.Framework;

namespace The_ancient_s_wizard_dungeon
{
    public class DropEnMapa
    {
        public Drop Drop { get; private set; }
        public Vector2 Posicion { get; private set; }

        public float TiempoRestante { get; private set; } = 10f;
        public bool Visible { get; private set; } = true;
        public bool Expirado => TiempoRestante <= 0f;

        private float _temporizadorParpadeo;

        public DropEnMapa(Drop drop, Vector2 posicion)
        {
            Drop = drop;
            Posicion = posicion;
        }

        public void Actualizar(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            TiempoRestante -= deltaTime;

            // cuando le queden 3 segundos empieza a titilar.
            if (TiempoRestante <= 3f)
            {
                _temporizadorParpadeo += deltaTime;

                if (_temporizadorParpadeo >= 0.15f)
                {
                    Visible = !Visible;
                    _temporizadorParpadeo = 0f;
                }
            }
        }
    }
}