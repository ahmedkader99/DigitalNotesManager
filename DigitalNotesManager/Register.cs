using DigitalNotesManager.Data;
using DigitalNotesManager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DigitalNotesManager
{
    public partial class Register : Form
    {
        private NotesDbContext db = new NotesDbContext();
        public Register()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirmPass.Text)
            {
                MessageBox.Show("Passwords do not match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            //if (db.Users.Any(u => u.Username == txtUsename.Text))
            //{
            //    MessageBox.Show("Username already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            var user = new User { Username = txtUsename.Text, Password = txtPassword.Text };
            db.Users.Add(user);
            db.SaveChanges();
            MessageBox.Show("Registration successful", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
