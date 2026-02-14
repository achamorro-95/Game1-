using System.Drawing;

namespace UpDown.Game
{
    public class NPC
    {
        public Rectangle Rect;
        public float Vx, Vy;
        public int ChangeTimer;
        public string Name;
        public Direction Dir = Direction.Down;
    }
}
