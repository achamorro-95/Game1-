using System;
using System.Drawing;
using System.IO;

namespace UpDown.Game
{
   public class Assets
    {
        public Image SpriteUp, SpriteDown, SpriteLeft, SpriteRight;
        public Image Enemy, Bullet, Grass, Tree, House, Espada;
        public Image Bed, Table, Piso, PuertaIn;
        public Image AldeanaUp, AldeanaDown, AldeanaLeft, AldeanaRight;
        public Image House2;

        public Assets()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dir = Path.Combine(baseDir, "Assets");

            SpriteUp = Image.FromFile(Path.Combine(dir, "spriteUp.png"));
            SpriteDown = Image.FromFile(Path.Combine(dir, "spriteDown.png"));
            SpriteRight = Image.FromFile(Path.Combine(dir, "spriteRight.png"));
            SpriteLeft = Image.FromFile(Path.Combine(dir, "spriteLeft.png"));

            Enemy = Image.FromFile(Path.Combine(dir, "enemy.png"));
            Bullet = Image.FromFile(Path.Combine(dir, "bullet.png"));
            Grass = Image.FromFile(Path.Combine(dir, "grass.png"));
            Tree = Image.FromFile(Path.Combine(dir, "tree.png"));
            House = Image.FromFile(Path.Combine(dir, "casa1.png"));
            House2 = Image.FromFile(Path.Combine(dir, "CASA2.png"));

            Bed = Image.FromFile(Path.Combine(dir, "bed.png"));
            Table = Image.FromFile(Path.Combine(dir, "table.png"));
            Piso = Image.FromFile(Path.Combine(dir, "piso.png"));
            PuertaIn = Image.FromFile(Path.Combine(dir, "puertaIn.png"));

            AldeanaDown = Image.FromFile(Path.Combine(dir, "aldeanaDw.png"));
            AldeanaUp = Image.FromFile(Path.Combine(dir, "aldeanaUp.png"));
            AldeanaLeft = Image.FromFile(Path.Combine(dir, "aldeanaIzq.png"));
            AldeanaRight = Image.FromFile(Path.Combine(dir, "aldeanaDr.png"));

            Espada = Image.FromFile(Path.Combine(dir, "espada.png"));
        }
    }
}
