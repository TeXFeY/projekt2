using System;
using System.Linq;
using System.Windows.Forms;

namespace projekt1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            User korisnik = BazaPodataka.ListaKorisnika
                .FirstOrDefault(x => x.Username == username && x.Password == password);

            if (korisnik == null)
            {
                MessageBox.Show("Pogrešno korisničko ime ili lozinka!");
                return;
            }

            Form1 glavna = new Form1(korisnik);
            glavna.Show();
            this.Hide();
        }
    }
}