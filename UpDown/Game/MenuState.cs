using System;
using System.Collections.Generic;
using System.Text;

namespace UpDown.Game
{
    internal class MenuState
    {
        public bool Open { get; private set; } = false;
        public enum MenuPage { Main,Inventory}
        public MenuPage Page { get; set; } = MenuPage.Main;
        int selected = 0;
        readonly string[] items = new[] { "Continuar", "Inventario", "Salir" };
        public int SelectedIndex => selected;
        public string SelectedItem => items[selected];

        public string[] Items => items; 
        public void Toggle()
        {
            Open = !Open;
            if (!Open) Page = MenuPage.Main;
        }
        public void MoveUp()

        {
            if (!Open) return;
            selected--;
            if (selected < 0) selected = items.Length - 1;
        }
        public void MoveDown()
        {
            if (!Open) return;
            selected++;
            if (selected >= items.Length) selected = 0;
        }
        public string Confirm()
        {
            if (!Open) return ""; 
            return SelectedItem;
        }
    }
}
