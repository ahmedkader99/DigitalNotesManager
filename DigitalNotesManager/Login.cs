using DigitalNotesManager.Data;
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
    public partial class Login : Form
    {
        private NotesDbContext db = new NotesDbContext();
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var name = txtUsername.Text.Trim();
            var pass = txtPassword.Text;

            var user = db.Users.FirstOrDefault(u => u.Username == name && u.Password == pass);

            if (user != null)
            {
                var main = new Main(user.UserId);
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("User Name or Password is Wrong ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
