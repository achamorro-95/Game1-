using System;
using System.Drawing;
using System.Windows.Forms;
using UpDown.Game;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UpDown
{
    public partial class Form1 : Form
    {
        GameWorld world;
        Assets assets;
        MenuState menuState;
        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();

            Text = "Top Down";
            ClientSize = new Size(800, 800);
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            assets = new Assets();
            world = new GameWorld(assets, ClientSize.Width, ClientSize.Height);
            menuState = new MenuState();

            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
        }

        void GameLoop(object sender, EventArgs e)
        {
            // input -> world
            world.Up = (ModifierKeys == Keys.None) ? world.Up : world.Up; // (ignora esto)
           
            if (!menuState.Open)
            {
                world.Update(ClientSize.Width, ClientSize.Height);
            }
            Invalidate();
        }
        void DrawMenu(Graphics g )
        {
            int w = 360;
            int h = 260; 
            int x = (ClientSize.Width - w) / 2;
            int y = (ClientSize.Height - h)/ 2;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(bg, x, y,w,h);
            using Font title = new Font("Arial", 18, FontStyle.Bold);
            using Font itemFont = new Font("Arial", 14, FontStyle.Regular);

            g.DrawString("MENÚ", title, Brushes.White, x + 120, y + 20);

            int startY = y + 80;
            for (int i = 0; i < menuState.Items.Length; i++)
            {
                bool sel = (i == menuState.SelectedIndex);
                Brush b = sel ? Brushes.Yellow : Brushes.White;

                string text = (sel ? "> " : "  ") + menuState.Items[i];
                g.DrawString(text, itemFont, b, x + 60, startY + i * 35);
            }

            using Font hint = new Font("Arial", 10);
            g.DrawString("ESC = cerrar | ↑↓ = mover | Enter = seleccionar", hint, Brushes.LightGray, x + 20, y + h - 30);
        
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            world.Draw(e.Graphics, ClientSize.Width, ClientSize.Height);
            if (menuState.Open)
            {
                if (menuState.Page == MenuState.MenuPage.Main) DrawMenu(e.Graphics);
                else DrawInventory(e.Graphics);
            }
        }
        void DrawInventory(Graphics g)
        {
            int w = 420;
            int h = 260;
            int x = (ClientSize.Width - w) / 2;
            int y = (ClientSize.Height - h) / 2;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(200, 0, 0, 0)))
                g.FillRectangle(bg, x, y, w, h);

            g.DrawRectangle(Pens.White, x, y, w, h);

            using Font title = new Font("Arial", 18, FontStyle.Bold);
            using Font itemFont = new Font("Arial", 14);
            using Font hint = new Font("Arial", 10);

            g.DrawString("INVENTARIO", title, Brushes.White, x + 120, y + 20);

            var inv = world.Inventory;

            int startY = y + 80;
            g.DrawString($"Dinero: {inv.Money}", itemFont, Brushes.Yellow, x + 60, startY + 0);
            g.DrawString($"Madera: {inv.Wood}", itemFont, Brushes.White, x + 60, startY + 35);
            g.DrawString($"Comida: {inv.Food}", itemFont, Brushes.White, x + 60, startY + 70);

            g.DrawString("ESC = volver", hint, Brushes.LightGray, x + 20, y + h - 30);
        }
        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) world.Up = true;
            if (e.KeyCode == Keys.Down) world.Down = true;
            if (e.KeyCode == Keys.Left) world.Left = true;
            if (e.KeyCode == Keys.Right) world.Right = true;

            if (e.KeyCode == Keys.Space) world.ShootHeld = true;

            // IMPORTANTE: pressed (solo 1 tick)
            if (e.KeyCode == Keys.E) world.InteractPressed = true;
            if(e.KeyCode == Keys.T) world.attackPressed = true; 
        }

        void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) world.Up = false;
            if (e.KeyCode == Keys.Down) world.Down = false;
            if (e.KeyCode == Keys.Left) world.Left = false;
            if (e.KeyCode == Keys.Right) world.Right = false;

            if (e.KeyCode == Keys.Space) world.ShootHeld = false;

            if(e.KeyCode == Keys.Escape)
            {
                menuState.Toggle();
                return;

            }
            if (menuState.Open)
            {
                if (e.KeyCode == Keys.Up) menuState.MoveUp();
                if (e.KeyCode == Keys.Down) menuState.MoveDown();

                if(e.KeyCode == Keys.Enter)
                {
                    string action = menuState.Confirm();
                    if (action == "continuar") menuState.Toggle();
                    else if(action == "Inventario")
                    {
                        menuState.Page = MenuState.MenuPage.Inventory;
                    }
                    else if(action == "Salir")
                    {
                        Close();
                    }
                }
                return;
            }

        }
    }
}
