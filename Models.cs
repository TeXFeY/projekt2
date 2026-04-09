using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace projekt1
{
    public enum UserRole
    {
        Manager,
        Employee
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }

        public override string ToString()
        {
            if (Role == UserRole.Manager)
                return Username + " (Šef)";

            return Username + " (Radnik)";
        }
    }

    public class Projekt
    {
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public string DodijeljeniRadnik { get; set; }
        public int PostotakIzgradjenosti { get; set; }
        public string DnevnikRada { get; set; }
        public List<string> Datoteke { get; set; }

        public Projekt()
        {
            Datoteke = new List<string>();
            DnevnikRada = "";
        }

        public override string ToString()
        {
            return Naziv + " (" + PostotakIzgradjenosti + "%) - " + DodijeljeniRadnik;
        }
    }

    [Serializable]
    public class DataStore
    {
        public List<Projekt> Projekti { get; set; }
        public List<User> Korisnici { get; set; }

        public DataStore()
        {
            Projekti = new List<Projekt>();
            Korisnici = new List<User>();
        }
    }

    public static class BazaPodataka
    {
        public static List<Projekt> ListaProjekata = new List<Projekt>();
        public static List<User> ListaKorisnika = new List<User>();

        private static readonly string putanjaDoXml =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.xml");

        public static void UcitajPodatke()
        {
            try
            {
                if (File.Exists(putanjaDoXml))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(DataStore));

                    using (FileStream fs = new FileStream(putanjaDoXml, FileMode.Open))
                    {
                        DataStore data = (DataStore)serializer.Deserialize(fs);

                        if (data != null)
                        {
                            ListaProjekata = data.Projekti ?? new List<Projekt>();
                            ListaKorisnika = data.Korisnici ?? new List<User>();
                        }
                    }
                }
            }
            catch
            {
                ListaProjekata = new List<Projekt>();
                ListaKorisnika = new List<User>();
            }

            if (ListaKorisnika.Count == 0)
            {
                ListaKorisnika.Add(new User
                {
                    Username = "sef",
                    Password = "lozinka",
                    Role = UserRole.Manager
                });

                ListaKorisnika.Add(new User
                {
                    Username = "radnik",
                    Password = "lozinka",
                    Role = UserRole.Employee
                });

                SpremiPodatke();
            }
        }

        public static void SpremiPodatke()
        {
            DataStore data = new DataStore();
            data.Projekti = ListaProjekata;
            data.Korisnici = ListaKorisnika;

            XmlSerializer serializer = new XmlSerializer(typeof(DataStore));

            using (FileStream fs = new FileStream(putanjaDoXml, FileMode.Create))
            {
                serializer.Serialize(fs, data);
            }
        }

        public static string OsigurajFolderZaProjekt(string nazivProjekta)
        {
            string safeName = nazivProjekta;

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                safeName = safeName.Replace(c.ToString(), "_");
            }

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "attachments", safeName);
            Directory.CreateDirectory(folder);
            return folder;
        }

        public static bool JeSlika(string putanja)
        {
            string ext = Path.GetExtension(putanja).ToLower();

            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif";
        }

        public static void OtvoriDatoteku(string putanja)
        {
            if (!File.Exists(putanja))
                return;

            Process.Start(new ProcessStartInfo(putanja) { UseShellExecute = true });
        }

        public static List<User> DohvatiRadnike()
        {
            return ListaKorisnika
                .Where(x => x.Role == UserRole.Employee)
                .OrderBy(x => x.Username)
                .ToList();
        }

        public static bool PostojiKorisnik(string username)
        {
            return ListaKorisnika.Any(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public static bool DodajRadnika(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            if (PostojiKorisnik(username))
                return false;

            ListaKorisnika.Add(new User
            {
                Username = username.Trim(),
                Password = password,
                Role = UserRole.Employee
            });

            SpremiPodatke();
            return true;
        }
    }
}