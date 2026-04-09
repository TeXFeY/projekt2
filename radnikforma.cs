using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace projekt1
{
    public partial class radnikforma : Form
    {
        private string korisnickoIme;

        public radnikforma(string username)
        {
            InitializeComponent();
            korisnickoIme = username;
            UcitajProjekte();
        }

        private void UcitajProjekte()
        {
            listBoxProjects.Items.Clear();

            foreach (var p in BazaPodataka.ListaProjekata)
            {
                if (p.DodijeljeniRadnik.Equals(korisnickoIme, StringComparison.OrdinalIgnoreCase))
                {
                    listBoxProjects.Items.Add(p);
                }
            }
        }

        private Projekt TrenutniProjekt()
        {
            return listBoxProjects.SelectedItem as Projekt;
        }

        private void PrikaziProjekt()
        {
            Projekt p = TrenutniProjekt();

            if (p == null)
            {
                textBoxOpis.Text = "";
                textBoxDnevnik.Text = "";
                listBoxFiles.Items.Clear();
                pictureBoxPreview.Image = null;
                numericUpDownProgress.Value = 0;
                return;
            }

            textBoxOpis.Text = p.Opis;
            textBoxDnevnik.Text = p.DnevnikRada;
            numericUpDownProgress.Value = p.PostotakIzgradjenosti;

            listBoxFiles.Items.Clear();
            foreach (string file in p.Datoteke)
            {
                listBoxFiles.Items.Add(file);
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
                    using (var bmpTemp = new Bitmap(putanja))
                    {
                        pictureBoxPreview.Image = new Bitmap(bmpTemp);
                    }
                }
                catch
                {
                    pictureBoxPreview.Image = null;
                }
            }
        }

        private void listBoxProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrikaziProjekt();
        }

        private void buttonSaveProgress_Click(object sender, EventArgs e)
        {
            Projekt p = TrenutniProjekt();

            if (p == null)
            {
                MessageBox.Show("Odaberi projekt.");
                return;
            }

            p.PostotakIzgradjenosti = (int)numericUpDownProgress.Value;

            if (!string.IsNullOrWhiteSpace(textBoxNewNote.Text))
            {
                p.DnevnikRada += DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " - " + textBoxNewNote.Text + Environment.NewLine;
            }

            BazaPodataka.SpremiPodatke();
            textBoxNewNote.Clear();
            PrikaziProjekt();

            MessageBox.Show("Napredak spremljen.");
        }

        private void buttonAddFile_Click(object sender, EventArgs e)
        {
            Projekt p = TrenutniProjekt();

            if (p == null)
            {
                MessageBox.Show("Odaberi projekt.");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Odaberi datoteku";
            ofd.Filter = "Sve datoteke|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string folder = BazaPodataka.OsigurajFolderZaProjekt(p.Naziv);
                    string ime = Path.GetFileName(ofd.FileName);
                    string novaPutanja = Path.Combine(folder, ime);

                    File.Copy(ofd.FileName, novaPutanja, true);

                    if (!p.Datoteke.Contains(novaPutanja))
                    {
                        p.Datoteke.Add(novaPutanja);
                    }

                    p.DnevnikRada += DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " - Dodana datoteka: " + ime + Environment.NewLine;

                    BazaPodataka.SpremiPodatke();
                    PrikaziProjekt();

                    MessageBox.Show("Datoteka je dodana.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška: " + ex.Message);
                }
            }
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