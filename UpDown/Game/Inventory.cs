using System;
using System.Collections.Generic;
using System.Text;

namespace UpDown.Game
{
    public  class Inventory
    {
        public int Money { get; private set; }
        public int Wood { get; private set; }
        public int Food { get; private set; }
        public Inventory(int money = 0, int wood = 0, int food = 0)
        {
            Money = money;
            Food = food;
            Wood = wood;

        }
        public void AddMoney(int amout) => Money = ClampNonNegative(Money + amout);
        public void AddWood(int amount) => Wood = ClampNonNegative(Wood + amount);
        public void AddFood(int amount) => Food = ClampNonNegative(Food + amount);

        int ClampNonNegative(int v) => v < 0 ? 0 : v;
    }

}