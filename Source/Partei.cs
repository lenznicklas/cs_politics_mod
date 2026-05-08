using UnityEngine;

namespace Stadtpolitik
{
    public class Partei
    {
        public string Name;
        public string Kurzname;
        public string Beschreibung;
        public int Stimmen;
        public int Sitze;
        public Color32 Farbe;

        public Partei(string name, string kurzname, string beschreibung, Color32 farbe)
        {
            Name = name;
            Kurzname = kurzname;
            Beschreibung = beschreibung;
            Stimmen = 0;
            Sitze = 0;
            Farbe = farbe;
        }
    }

    public class PolitikEinstellungen
    {
        public int ResidentialTax;
        public int CommercialTax;
        public int IndustrialTax;
        public int OfficeTax;

        public bool GreenMobility;
        public bool BusinessSubsidies;
        public bool SocialHousing;
        public bool LawAndOrder;
        public bool TraditionalValues;
    }
}
