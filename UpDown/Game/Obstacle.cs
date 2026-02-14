using System.Drawing;

namespace UpDown.Game
{
    public enum ObsType { Tree, House, Other}
    public class Obstacle
    {
        public Rectangle Rect { get; set; }
        public Image? Img { get; set; }
        public ObsType Type { get; set; }
    }
}
