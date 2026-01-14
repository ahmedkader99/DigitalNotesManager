using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace DigitalNotesManager.Controls
{
    public class CategoryChangedEventArgs : EventArgs
    {
        public string NewCategory { get; set; }
    }
    internal class CategorySelector :UserControl
    {
        private ComboBox combo;
        private Button btnAdd;
        public event EventHandler<CategoryChangedEventArgs> CategoryChanged;

        public string SelectedCategory
        {
            get => combo.SelectedItem?.ToString();
            set => combo.SelectedItem = value;
        }

        public CategorySelector()
        {
            combo = new ComboBox() { Left = 0, Top = 0, Width = 140 };
            combo.Items.AddRange(new string[] { "Personal", "Work", "Ideas", "Study", "Sports", "Other" });
            combo.SelectedIndexChanged += Combo_SelectedIndexChanged;

            btnAdd = new Button() { Left = 150, Top = 0, Width = 50, Text = "+" };
            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(combo);
            this.Controls.Add(btnAdd);
            this.Width = 210; this.Height = combo.Height;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var input = Interaction.InputBox("New category:", "Add Category", "");
            if (!string.IsNullOrWhiteSpace(input) && !combo.Items.Contains(input))
            {
                combo.Items.Add(input);
                combo.SelectedItem = input;
            }
        }

        private void Combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CategoryChanged?.Invoke(this, new CategoryChangedEventArgs() { NewCategory = SelectedCategory });
        }
    }
}
