using System;
using System.Collections.Generic;
using System.Text;

namespace UpDown.Game
{
    internal class House
    {
        public Rectangle Rect;
        public Rectangle Door;

        public Image FloorImg;
        public List<ObsInterior> Solids = new();
        public List<NPC> Npcs = new();
    }
}
