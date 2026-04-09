using System;
using System.Windows.Forms;

namespace projekt1
{
    public partial class Form1 : Form
    {
        private User ulogiraniKorisnik;

        public Form1(User korisnik)
        {
            InitializeComponent();
            ulogiraniKorisnik = korisnik;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            labelWelcome.Text = "Prijavljen korisnik: " + ulogiraniKorisnik.Username + " (" + ulogiraniKorisnik.Role.ToString() + ")";

            if (ulogiraniKorisnik.Role == UserRole.Manager)
            {
                buttonManager.Enabled = true;
                buttonEmployee.Enabled = false;
            }
            else
            {
                buttonManager.Enabled = false;
                buttonEmployee.Enabled = true;
            }
        }

        private void buttonManager_Click(object sender, EventArgs e)
        {
            sefforma f = new sefforma();
            f.ShowDialog();
        }

        private void buttonEmployee_Click(object sender, EventArgs e)
        {
            radnikforma f = new radnikforma(ulogiraniKorisnik.Username);
            f.ShowDialog();
        }
    }
}