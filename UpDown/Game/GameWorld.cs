using System;
using System.Collections.Generic;
using System.Drawing;


namespace UpDown.Game
{
    public class GameWorld
    {
        // inventario 
        public Inventory Inventory { get; private set; } = new Inventory(money: 50, wood: 2, food: 3);

        // ===== Dependencias =====
        readonly Assets assets;
        readonly Random rng = new Random();

        // ===== Estado del mundo =====
        public bool InsideHouse { get; private set; }

        readonly int WORLD_W = 3000;
        readonly int WORLD_H = 3000;

        readonly int IN_W = 800;
        readonly int IN_H = 800;

        public Point Camera { get; private set; }

        // ===== Player / Enemy =====
        Rectangle player;
        Rectangle enemy;
        Rectangle playerIn;
        float playerSpeed = 5f;
        float enemySpeed = 3f;

        Direction currentDir = Direction.Down;
        Direction outsideDir = Direction.Down;

        Point outsidePlayerPos;

        // ===== Input (lo setea Form1) =====
        public bool Up, Down, Left, Right;
        public bool ShootHeld;
        public bool InteractPressed; // importante: “pressed” (1 tick)

        // ===== Bullets =====
        readonly List<Bullet> bullets = new();
        int shootCooldown = 0;
        int shootDelay = 10;

        // ===== Obstáculos / puertas =====
        readonly List<Obstacle> obstacles = new();
        readonly List<Rectangle> houseDoors = new();

        // ===== Interior =====
        readonly List<ObsInterior> interiorSolids = new();
        Rectangle interiorExitDoor;

        // ===== NPC =====
        readonly List<NPC> npcInteriores = new();

        // ===== Fondo =====
        Bitmap? backgroundCache;
        int tileSize = 64;

        //chop 
        public bool attackPressed = false;
        bool attacking = false;
        const int ATTACK_FRAME = 10;
        int attackedTimer = 0; 

        // ARBOLES 
        const int TREE_W = 60;
        const int TREE_H = 90;
        const int TREE_COUNT =100;
        const int TREE_SEED = 12345;
        // ===== UI =====
        public int Score { get; private set; } = 0;
        public string InfoText { get; private set; } = "";
        int infoTimer = 0;

        public GameWorld(Assets assets, int screenW, int screenH)
        {
            this.assets = assets;

            // Player/Enemy iniciales (mundo exterior)
            player = new Rectangle(screenW / 2 - 25, screenH / 2 - 25, 50, 50);
            enemy = new Rectangle(screenW / 2 - 50, screenH / 2 - 100, 50, 50);

            BuildBackground();
            BuildOutsideWorld();
            BuildInteriorStatic();     // muebles fijos (una vez)
            BuildInteriorRuntime();    // puerta interior, playerIn, etc (al entrar también)
        }

        // =========================================================
        // BUILD
        // =========================================================

        void BuildOutsideWorld()
        {
            

            Rectangle house1 = new Rectangle(500, 500, 300, 300);
            Rectangle house2 = new Rectangle(1200, 900, 300, 300);
            Rectangle house3 = new Rectangle(200, 900, 300, 300);

            obstacles.Add(new Obstacle { Rect = house1, Img = assets.House, Type = ObsType.House });
            obstacles.Add(new Obstacle { Rect = house2, Img = assets.House,Type = ObsType.House});
            obstacles.Add(new Obstacle { Rect = house3, Img = assets.House2,Type = ObsType.House });

            houseDoors.Add(new Rectangle(house1.X + house1.Width / 2 - 20, house1.Bottom + 5, 40, 30));
            houseDoors.Add(new Rectangle(house2.X + house2.Width / 2 - 20, house2.Bottom + 5, 40, 30));

            houseDoors.Add(new Rectangle(house3.X + house3.Width / 2 - 20, house3.Bottom + 5, 40, 30));
            GenerateTrees(TREE_SEED,TREE_COUNT);    
        }

        void BuildInteriorStatic()
        {
            // Puerta decorativa (la imagen arriba)
            interiorSolids.Add(new ObsInterior { Rect = new Rectangle(0, 40, IN_W, 150), Img = assets.PuertaIn });

            // Cama / mesa
            interiorSolids.Add(new ObsInterior { Rect = new Rectangle(50, 500, 120, 140), Img = assets.Bed });
            interiorSolids.Add(new ObsInterior { Rect = new Rectangle(IN_W / 2, IN_H / 2, 100, 100), Img = assets.Table });

            // NPC
            npcInteriores.Add(new NPC { Rect = new Rectangle(300, 350, 48, 64) });
        }

        
        void BuildInteriorRuntime()
        {
            playerIn = new Rectangle(IN_W / 2 - 25, IN_H - 120, 50, 50);

            // puerta invisible de salida (solo detector)
            int doorW = 120, doorH = 80;
            int doorX = IN_W / 2 - doorW / 2;
            int doorY = 150; // donde quieres detectar salida
            interiorExitDoor = new Rectangle(doorX, doorY, doorW, doorH);
        }

        void BuildBackground()
        {
            backgroundCache?.Dispose();
            backgroundCache = new Bitmap(WORLD_W, WORLD_H);

            using (Graphics bg = Graphics.FromImage(backgroundCache))
            {
                for (int x = 0; x < WORLD_W; x += tileSize)
                    for (int y = 0; y < WORLD_H; y += tileSize)
                        bg.DrawImage(assets.Grass, x, y, tileSize, tileSize);
            }
        }
        void GenerateTrees(int seed, int count)
        {
            var r = new Random(seed);

            // zonas donde NO queremos árboles (cerca de puertas)
            List<Rectangle> noZones = new List<Rectangle>();
            foreach (var d in houseDoors)
            {
                var z = d;
                z.Inflate(120, 120);
                noZones.Add(z);
            }

            int remaining = count;
            int tries = 0;
            int maxTries = count * 80;

            while (remaining > 0 && tries < maxTries)
            {
                tries++;

                int x = r.Next(0, WORLD_W - TREE_W);
                int y = r.Next(0, WORLD_H - TREE_H);

                Rectangle treeRect = new Rectangle(x, y, TREE_W, TREE_H);

                bool blocked = false;

                // no encima de casas / otros obstáculos
                foreach (var o in obstacles)
                {
                    if (treeRect.IntersectsWith(o.Rect))
                    {
                        blocked = true;
                        break;
                    }
                }
                if (blocked) continue;

                // no en zonas prohibidas (puertas)
                foreach (var z in noZones)
                {
                    if (treeRect.IntersectsWith(z))
                    {
                        blocked = true;
                        break;
                    }
                }
                if (blocked) continue;

                obstacles.Add(new Obstacle { Rect = treeRect, Img = assets.Tree,Type = ObsType.Tree });
                remaining--; // ✅ AQUÍ ESTÁ EL FIX
            }
        }

        // =========================================================
        // UPDATE
        // =========================================================
        public void Update(int screenW, int screenH)
        {
            if (infoTimer > 0) infoTimer--;
            else InfoText = "";

            if (!InsideHouse)
            {
                if (attackPressed && !attacking)
                {
                    attacking = true;
                    attackedTimer = ATTACK_FRAME;
                    TryChopTree(); // corta una vez al iniciar
                }

                if (attacking)
                {
                    attackedTimer--;
                    if (attackedTimer <= 0) attacking = false;
                }
                UpdatePlayerOutside();
                UpdateEnemy();
                UpdateCamera(screenW, screenH);

                if (ShootHeld && shootCooldown <= 0)
                {
                    Shoot();
                    shootCooldown = shootDelay;
                }
                if (shootCooldown > 0) shootCooldown--;

                UpdateBullets();
                CollisionBullet();
               
            }
            else
            {
                UpdatePlayerInterior();
                UpdateNPC();
            }

            HandleInteract();   // entrar/salir + hablar

            // MUY IMPORTANTE: InteractPressed dura 1 tick
            InteractPressed = false;
            attackPressed = false; 
        }
        Rectangle GetPlayerScreenRect()
        {
            return new Rectangle(player.X - Camera.X, player.Y - Camera.Y, player.Width, player.Height);

        }
        void DrawSword(Graphics g)
        {
            Rectangle p = GetPlayerScreenRect();

            int w = 40, h = 40;  // tamaño de la espada
            int gap = 6;         // distancia pegada al jugador

            Rectangle sword = currentDir switch
            {
                Direction.Up =>
                    new Rectangle(p.X + p.Width / 2 - w / 2, p.Y - h + gap, w, h),

                Direction.Down =>
                    new Rectangle(p.X + p.Width / 2 - w / 2, p.Bottom - gap, w, h),

                Direction.Left =>
                    new Rectangle(p.X - w + gap, p.Y + p.Height / 2 - h / 2, w, h),

                _ => // Right
                    new Rectangle(p.Right - gap, p.Y + p.Height / 2 - h / 2, w, h),
            };

            g.DrawImage(assets.Espada, sword);

            // debug opcional:
            // g.DrawRectangle(Pens.Yellow, sword);
        }

        void HandleInteract()
        {
            if (!InteractPressed) return;

            // ===== ADENTRO: salir =====
            if (InsideHouse)
            {
                if (playerIn.IntersectsWith(interiorExitDoor))
                {
                    InsideHouse = false;
                    player.X = outsidePlayerPos.X;
                    player.Y = outsidePlayerPos.Y + 60;
                    currentDir = outsideDir;
                    InfoText = "Saliste de la casa";
                    infoTimer = 60;
                    return;
                }

                // hablar con NPC
                foreach (var npc in npcInteriores)
                {

                    Rectangle zone = npc.Rect;
                    zone.Inflate(40, 40);
                    if (playerIn.IntersectsWith(zone))
                    {
                        InfoText = "Hola soy " + npc.Name;
                        infoTimer = 90;
                        return;
                    }
                }

                return;
            }

            // ===== AFUERA: entrar =====
            foreach (var door in houseDoors)
            {
                if (player.IntersectsWith(door))
                {
                    InsideHouse = true;

                    outsidePlayerPos = new Point(player.X, player.Y);
                    outsideDir = currentDir;

                    BuildInteriorRuntime();

                    InfoText = "Entraste a la casa";
                    infoTimer = 60;
                    return;
                }
            }
        }
        void TryChopTree()
        {
            Rectangle hit = GetSword();

            for(int i = obstacles.Count - 1; i >= 0; i--)
            {
                if (obstacles[i].Type != ObsType.Tree) continue;
                   Rectangle trunk = new Rectangle(
                    obstacles[i].Rect.X + 12,
                    obstacles[i].Rect.Y + 50,
                    obstacles[i].Rect.Width - 24,
                    obstacles[i].Rect.Height - 55
                );

                if (hit.IntersectsWith(trunk))
                {
                    obstacles.RemoveAt(i);
                    Inventory.AddWood(5);
                    InfoText = "+1 Madera";
                    
                    infoTimer = 45; 
                    return ;
                }
            }
        }
        Rectangle GetSword()
        {
            int range = 45;
            int sizeW = 40;
            int sizeH = 40;

            int cx = player.X + player.Width / 2;
            int cy = player.Y + player.Height / 2; 
            return currentDir switch
            {
           
                Direction.Up => new Rectangle(cx - sizeW / 2, player.Y - range, sizeW, sizeH),
                Direction.Down => new Rectangle(cx - sizeW / 2, player.Bottom + (range - sizeH), sizeW, sizeH),
                Direction.Left => new Rectangle(player.X - range, cy - sizeH / 2, sizeW, sizeH),
                _ => new Rectangle(player.Right + (range - sizeW), cy - sizeH / 2, sizeW, sizeH),
            };
        
        }

        void UpdatePlayerOutside()
        {
            int oldX = player.X;
            int oldY = player.Y;

            float px = player.X;
            float py = player.Y;

            if (Left) px -= playerSpeed;
            if (Right) px += playerSpeed;
            if (Up) py -= playerSpeed;
            if (Down) py += playerSpeed;

            player.X = (int)px;
            player.Y = (int)py;

            if (player.X < 0) player.X = 0;
            if (player.Y < 0) player.Y = 0;
            if (player.Right > WORLD_W) player.X = WORLD_W - player.Width;
            if (player.Bottom > WORLD_H) player.Y = WORLD_H - player.Height;

            if (Left) currentDir = Direction.Left;
            else if (Right) currentDir = Direction.Right;
            else if (Up) currentDir = Direction.Up;
            else if (Down) currentDir = Direction.Down;

            Rectangle near = player;
            near.Inflate(200, 200); 

            foreach (var o in obstacles)
            {
                // si el obstáculo está lejos, skip
                if (!o.Rect.IntersectsWith(near))
                    continue;

                Rectangle solid = o.Rect;

                if (o.Type == ObsType.Tree)
                {
                    solid = new Rectangle(
                        o.Rect.X + 12,
                        o.Rect.Y + 50,
                        o.Rect.Width - 24,
                        o.Rect.Height - 55
                    );
                }

                if (player.IntersectsWith(solid))
                {
                    player.X = oldX;
                    player.Y = oldY;
                    break;
                }
            }
        }

        void UpdatePlayerInterior()
        {
            int oldX = playerIn.X;
            int oldY = playerIn.Y;

            float px = playerIn.X;
            float py = playerIn.Y;

            if (Left) px -= playerSpeed;
            if (Right) px += playerSpeed;
            if (Up) py -= playerSpeed;
            if (Down) py += playerSpeed;

            playerIn.X = (int)px;
            playerIn.Y = (int)py;

            if (playerIn.X < 0) playerIn.X = 0;
            if (playerIn.Y < 0) playerIn.Y = 0;
            if (playerIn.Right > IN_W) playerIn.X = IN_W - playerIn.Width;
            if (playerIn.Bottom > IN_H) playerIn.Y = IN_H - playerIn.Height;

            if (Left) currentDir = Direction.Left;
            else if (Right) currentDir = Direction.Right;
            else if (Up) currentDir = Direction.Up;
            else if (Down) currentDir = Direction.Down;

            foreach (var o in interiorSolids)
            {
                if (playerIn.IntersectsWith(o.Rect))
                {
                    playerIn.X = oldX;
                    playerIn.Y = oldY;
                    break;
                }
            }
        }

        void UpdateNPC()
        {
            foreach (var npc in npcInteriores)
            {
                npc.ChangeTimer--;
                if (npc.ChangeTimer <= 0)
                {
                    npc.ChangeTimer = rng.Next(30, 90);
                    int d = rng.Next(5);
                    float spd = 2f;
                    npc.Vx = 0; npc.Vy = 0;

                    if (d == 0) { npc.Vx = -spd; npc.Dir = Direction.Left; }
                    else if (d == 1) { npc.Vx = spd; npc.Dir = Direction.Right; }
                    else if (d == 2) { npc.Vy = -spd; npc.Dir = Direction.Up; }
                    else if (d == 3) { npc.Vy = spd; npc.Dir = Direction.Down; }
                }

                int oldX = npc.Rect.X;
                int oldY = npc.Rect.Y;

                npc.Rect.X += (int)npc.Vx;
                npc.Rect.Y += (int)npc.Vy;

                if (npc.Rect.X < 0) npc.Rect.X = 0;
                if (npc.Rect.Y < 0) npc.Rect.Y = 0;
                if (npc.Rect.Right > IN_W) npc.Rect.X = IN_W - npc.Rect.Width;
                if (npc.Rect.Bottom > IN_H) npc.Rect.Y = IN_H - npc.Rect.Height;

                foreach (var o in interiorSolids)
                {
                    if (npc.Rect.IntersectsWith(o.Rect))
                    {
                        npc.Rect.X = oldX;
                        npc.Rect.Y = oldY;
                        npc.Vx = 0; npc.Vy = 0;
                        break;
                    }
                }
            }
        }

        void UpdateEnemy()
        {
            int pcx = player.X + player.Width / 2;
            int pcy = player.Y + player.Height / 2;

            int ecx = enemy.X + enemy.Width / 2;
            int ecy = enemy.Y + enemy.Height / 2;

            float dx = pcx - ecx;
            float dy = pcy - ecy;

            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len <= 0.001f) return;

            dx /= len; dy /= len;
            enemy.X += (int)(dx * enemySpeed);
            enemy.Y += (int)(dy * enemySpeed);
        }

        void UpdateCamera(int screenW, int screenH)
        {
            int pcx = player.X + player.Width / 2;
            int pcy = player.Y + player.Height / 2;

            Camera = new Point(pcx - screenW / 2, pcy - screenH / 2);

            if (Camera.X < 0) Camera = new Point(0, Camera.Y);
            if (Camera.Y < 0) Camera = new Point(Camera.X, 0);

            if (Camera.X > WORLD_W - screenW) Camera = new Point(WORLD_W - screenW, Camera.Y);
            if (Camera.Y > WORLD_H - screenH) Camera = new Point(Camera.X, WORLD_H - screenH);
        }

        void Shoot()
        {
            var b = new Bullet();
            int size = 12;

            int cx = player.X + player.Width / 2;
            int cy = player.Y + player.Height / 2;

            b.Rect = new Rectangle(cx - size / 2, cy - size / 2, size, size);

            float speed = 8f;
            switch (currentDir)
            {
                case Direction.Left: b.Vx = -speed; b.Vy = 0; break;
                case Direction.Right: b.Vx = speed; b.Vy = 0; break;
                case Direction.Up: b.Vx = 0; b.Vy = -speed; break;
                default: b.Vx = 0; b.Vy = speed; break;
            }

            bullets.Add(b);
        }

        void UpdateBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Rect.X += (int)bullets[i].Vx;
                bullets[i].Rect.Y += (int)bullets[i].Vy;

                if (bullets[i].Rect.Right < 0 || bullets[i].Rect.Left > WORLD_W ||
                    bullets[i].Rect.Bottom < 0 || bullets[i].Rect.Top > WORLD_H)
                {
                    bullets.RemoveAt(i);
                }
            }
        }

        void CollisionBullet()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                if (bullets[i].Rect.IntersectsWith(enemy))
                {
                    bullets.RemoveAt(i);
                    Score += 10;
                    RespawnEnemy();
                    break;
                }
            }
        }

        void RespawnEnemy()
        {
            int size = enemy.Width;
            int x = 0, y = 0;
            int side = rng.Next(4);

            if (side == 0) { x = rng.Next(0, WORLD_W - size); y = -size; }
            else if (side == 1) { x = rng.Next(0, WORLD_W - size); y = WORLD_H + size; }
            else if (side == 2) { x = -size; y = rng.Next(0, WORLD_H - size); }
            else { x = WORLD_W + size; y = rng.Next(0, WORLD_H - size); }

            enemy = new Rectangle(x, y, enemy.Width, enemy.Height);
        }

        // =========================================================
        // DRAW
        // =========================================================
        public void Draw(Graphics g, int screenW, int screenH)
        {
            if (!InsideHouse)
            {
                // fondo
                if (backgroundCache != null)
                {
                    Rectangle src = new Rectangle(Camera.X, Camera.Y, screenW, screenH);
                    Rectangle dst = new Rectangle(0, 0, screenW, screenH);
                    g.DrawImage(backgroundCache, dst, src, GraphicsUnit.Pixel);
                }
                

                // obstáculos
                Rectangle viewWorld = new Rectangle(Camera.X, Camera.Y, screenW, screenH);

                foreach (var o in obstacles)
                {
                    // si NO está en pantalla, no lo dibujo
                    if (!o.Rect.IntersectsWith(viewWorld))
                        continue;

                    Rectangle sr = new Rectangle(
                        o.Rect.X - Camera.X,
                        o.Rect.Y - Camera.Y,
                        o.Rect.Width,
                        o.Rect.Height
                    );

                    if (o.Img != null)
                        g.DrawImage(o.Img, sr);
                }


                DrawPlayerOutside(g);
                if (attacking)
                {
                    DrawSword(g);
                }
                DrawEnemy(g);

                foreach (var b in bullets)
                {
                    Rectangle sr = new Rectangle(b.Rect.X - Camera.X, b.Rect.Y - Camera.Y, b.Rect.Width, b.Rect.Height);
                    g.DrawImage(assets.Bullet, sr);
                }
            }
            else
            {
                DrawInterior(g);
                DrawPlayerInterior(g);
            }
        }

        void DrawPlayerOutside(Graphics g)
        {
            Rectangle sr = new Rectangle(player.X - Camera.X, player.Y - Camera.Y, player.Width, player.Height);
            switch (currentDir)
            {
                case Direction.Left: g.DrawImage(assets.SpriteLeft, sr); break;
                case Direction.Right: g.DrawImage(assets.SpriteRight, sr); break;
                case Direction.Up: g.DrawImage(assets.SpriteUp, sr); break;
                default: g.DrawImage(assets.SpriteDown, sr); break;
            }
            
        }

        void DrawEnemy(Graphics g)
        {
            Rectangle sr = new Rectangle(enemy.X - Camera.X, enemy.Y - Camera.Y, enemy.Width, enemy.Height);
            g.DrawImage(assets.Enemy, sr);
        }

        void DrawInterior(Graphics g)
        {
            g.DrawImage(assets.Piso, 0, 0, IN_W, IN_H);

            foreach (var o in interiorSolids)
                g.DrawImage(o.Img, o.Rect);

            foreach (var npc in npcInteriores)
            {
                Image img = assets.AldeanaDown;
                if (npc.Dir == Direction.Up) img = assets.AldeanaUp;
                else if (npc.Dir == Direction.Left) img = assets.AldeanaLeft;
                else if (npc.Dir == Direction.Right) img = assets.AldeanaRight;
                g.DrawImage(img, npc.Rect);
            }

        }
        


        void DrawPlayerInterior(Graphics g)
        {
            switch (currentDir)
            {
                case Direction.Left: g.DrawImage(assets.SpriteLeft, playerIn); break;
                case Direction.Right: g.DrawImage(assets.SpriteRight, playerIn); break;
                case Direction.Up: g.DrawImage(assets.SpriteUp, playerIn); break;
                default: g.DrawImage(assets.SpriteDown, playerIn); break;
            }
        }
    }
}
