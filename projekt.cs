using System;
using System.Collections.Generic;


public class Projekt
{
    public string Naziv { get; set; }
    public string Opis { get; set; }
    public string DodijeljeniRadnik { get; set; }
    public int PostotakIzgradjenosti { get; set; } 
    public string DnevnikRada { get; set; } 

    public override string ToString()
    {
        return $"{Naziv} ({PostotakIzgradjenosti}%) - Radnik: {DodijeljeniRadnik}";
    }
}


public static class BazaPodataka
{
    public static List<Projekt> ListaProjekata = new List<Projekt>();
}
