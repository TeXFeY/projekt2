using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace projekt1
{
    public partial class sefforma : Form
    {
        public sefforma()
        {
            InitializeComponent();
            OsvjeziSve();
        }

        private Projekt TrenutniProjekt()
        {
            return listBoxProjects.SelectedItem as Projekt;
        }

        private void OsvjeziSve()
        {
            OsvjeziListuProjekata();
            OsvjeziRadnike();
            PrikaziDetalje();
        }

        private void OsvjeziListuProjekata()
        {
            listBoxProjects.Items.Clear();

            foreach (var p in BazaPodataka.ListaProjekata)
            {
                listBoxProjects.Items.Add(p);
            }
        }

        private void OsvjeziRadnike()
        {
            comboBoxRadnik.Items.Clear();
            listBoxRadnici.Items.Clear();

            var radnici = BazaPodataka.DohvatiRadnike();

            foreach (var r in radnici)
            {
                comboBoxRadnik.Items.Add(r);
                listBoxRadnici.Items.Add(r);
            }

            if (comboBoxRadnik.Items.Count > 0 && comboBoxRadnik.SelectedIndex == -1)
                comboBoxRadnik.SelectedIndex = 0;
        }

        private void PrikaziDetalje()
        {
            Projekt p = TrenutniProjekt();

            if (p == null)
            {
                textBoxProjectInfo.Text = "";
                listBoxFiles.Items.Clear();
                pictureBoxPreview.Image = null;
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Naziv: " + p.Naziv);
            sb.AppendLine("Dodijeljeni radnik: " + p.DodijeljeniRadnik);
            sb.AppendLine("Napredak: " + p.PostotakIzgradjenosti + "%");
            sb.AppendLine();
            sb.AppendLine("Opis:");
            sb.AppendLine(p.Opis);
            sb.AppendLine();
            sb.AppendLine("Dnevnik rada:");
            sb.AppendLine(p.DnevnikRada);

            textBoxProjectInfo.Text = sb.ToString();

            listBoxFiles.Items.Clear();
            foreach (string f in p.Datoteke)
            {
                listBoxFiles.Items.Add(f);
            }

            PrikaziPreview();
        }

        private void PrikaziPreview()
        {
            pictureBoxPreview.Image = null;

            if (listBoxFiles.SelectedItem == null)
                return;

            string putanja = listBoxFiles.SelectedItem.ToString();

            if (!File.Exists(putanja))
                return;

            if (BazaPodataka.JeSlika(putanja))
            {
                try
                {
                    using (var bmpTemp = new System.Drawing.Bitmap(putanja))
                    {
                        pictureBoxPreview.Image = new System.Drawing.Bitmap(bmpTemp);
                    }
                }
                catch
                {
                    pictureBoxPreview.Image = null;
                }
            }
        }

        private void buttonAddEmployee_Click(object sender, EventArgs e)
        {
            string username = textBoxNoviRadnikUsername.Text.Trim();
            string password = textBoxNoviRadnikPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Upiši username i lozinku za radnika.");
                return;
            }

            bool uspjeh = BazaPodataka.DodajRadnika(username, password);

            if (!uspjeh)
            {
                MessageBox.Show("Radnik nije dodan. Možda već postoji isti username.");
                return;
            }

            textBoxNoviRadnikUsername.Clear();
            textBoxNoviRadnikPassword.Clear();

            OsvjeziRadnike();
            MessageBox.Show("Radnik je uspješno dodan.");
        }

        private void buttonAddProject_Click(object sender, EventArgs e)
        {
            User odabraniRadnik = comboBoxRadnik.SelectedItem as User;

            if (string.IsNullOrWhiteSpace(textBoxNaziv.Text) ||
                string.IsNullOrWhiteSpace(textBoxOpis.Text) ||
                odabraniRadnik == null)
            {
                MessageBox.Show("Popuni sva polja i odaberi radnika.");
                return;
            }

            Projekt noviProjekt = new Projekt
            {
                Naziv = textBoxNaziv.Text.Trim(),
                Opis = textBoxOpis.Text.Trim(),
                DodijeljeniRadnik = odabraniRadnik.Username,
                PostotakIzgradjenosti = 0,
                DnevnikRada = DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " - Projekt kreiran." + Environment.NewLine
            };

            BazaPodataka.ListaProjekata.Add(noviProjekt);
            BazaPodataka.SpremiPodatke();

            textBoxNaziv.Clear();
            textBoxOpis.Clear();

            OsvjeziListuProjekata();
            MessageBox.Show("Projekt je dodan.");
        }

        private void listBoxProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrikaziDetalje();
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (listBoxFiles.SelectedItem == null)
            {
                MessageBox.Show("Odaberi datoteku.");
                return;
            }

            string putanja = listBoxFiles.SelectedItem.ToString();

            if (!File.Exists(putanja))
            {
                MessageBox.Show("Datoteka ne postoji.");
                return;
            }

            BazaPodataka.OtvoriDatoteku(putanja);
        }

        private void listBoxFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrikaziPreview();
        }
    }
}