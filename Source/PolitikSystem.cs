using UnityEngine;
using System;
using System.Collections.Generic;
using ColossalFramework;

namespace Stadtpolitik
{
    public static class PolitikSystem
    {
        public const int PARTEI_GRUEN = 0;
        public const int PARTEI_LIBERAL = 1;
        public const int PARTEI_SOZIAL = 2;
        public const int PARTEI_KONSERVATIV = 3;
        public const int PARTEI_RECHTS = 4;

        public const int STEUER_RESIDENTIAL = 0;
        public const int STEUER_COMMERCIAL = 1;
        public const int STEUER_INDUSTRIAL = 2;
        public const int STEUER_OFFICE = 3;

        public const int POLICY_GREEN_MOBILITY = 0;
        public const int POLICY_BUSINESS_SUBSIDIES = 1;
        public const int POLICY_SOCIAL_HOUSING = 2;
        public const int POLICY_LAW_AND_ORDER = 3;
        public const int POLICY_TRADITIONAL_VALUES = 4;

        private static List<Partei> parteien = new List<Partei>();
        private static Dictionary<ushort, int> hausParteien = new Dictionary<ushort, int>();
        private static List<int> koalition = new List<int>();

        private static System.Random zufall = new System.Random();
        private static PolitikEinstellungen einstellungen = new PolitikEinstellungen();

        private static int letzteWaehlerzahl = 0;
        private static int gesamtSitze = 100;
        private static int regierungsParteiIndex = -1;
        private static string aktiveVerordnung = "Keine";

        private static int wahlIntervallTage = 30;
        private static int tageBisNaechsteWahl = 30;

        public static void Initialisiere()
        {
            parteien.Clear();
            hausParteien.Clear();
            koalition.Clear();

            parteien.Add(
                new Partei(
                    "Gruene Partei",
                    "GRUEN",
                    "Oekologie, Bildung, Nahverkehr und soziale Stadtentwicklung.",
                    new Color32(70, 190, 90, 255)
                )
            );

            parteien.Add(
                new Partei(
                    "Wirtschaftsliberale Partei",
                    "LIB",
                    "Niedrige Unternehmenssteuern, Wachstum und Gewerbefoerderung.",
                    new Color32(245, 210, 40, 255)
                )
            );

            parteien.Add(
                new Partei(
                    "Sozialdemokratische Partei",
                    "SOZ",
                    "Soziales Wohnen, Bildung, Gesundheit und faire Steuern.",
                    new Color32(220, 70, 70, 255)
                )
            );

            parteien.Add(
                new Partei(
                    "Konservative Partei",
                    "KONS",
                    "Stabilitaet, Ordnung, Wirtschaft und traditionelle Stadtpolitik.",
                    new Color32(80, 90, 210, 255)
                )
            );

            parteien.Add(
                new Partei(
                    "Rechte Partei",
                    "RECHTS",
                    "Harte Ordnungspolitik, Sicherheit und restriktive Verordnungen.",
                    new Color32(130, 130, 130, 255)
                )
            );

            StandardEinstellungen();

            regierungsParteiIndex = -1;
            aktiveVerordnung = "Keine";

            if (wahlIntervallTage < 1)
            {
                wahlIntervallTage = 30;
            }

            tageBisNaechsteWahl = wahlIntervallTage;

            Debug.Log("[Stadtpolitik] Parteien und Einstellungen initialisiert.");
        }

        private static void StandardEinstellungen()
        {
            einstellungen.ResidentialTax = 10;
            einstellungen.CommercialTax = 10;
            einstellungen.IndustrialTax = 10;
            einstellungen.OfficeTax = 10;

            einstellungen.GreenMobility = false;
            einstellungen.BusinessSubsidies = false;
            einstellungen.SocialHousing = false;
            einstellungen.LawAndOrder = false;
            einstellungen.TraditionalValues = false;
        }

        public static List<Partei> Parteien
        {
            get { return parteien; }
        }

        public static Dictionary<ushort, int> HausParteien
        {
            get { return hausParteien; }
        }

        public static List<int> Koalition
        {
            get { return koalition; }
        }

        public static int LetzteWaehlerzahl
        {
            get { return letzteWaehlerzahl; }
        }

        public static int GesamtSitze
        {
            get { return gesamtSitze; }
        }

        public static int RegierungsParteiIndex
        {
            get { return regierungsParteiIndex; }
        }

        public static string AktiveVerordnung
        {
            get { return aktiveVerordnung; }
        }

        public static PolitikEinstellungen Einstellungen
        {
            get { return einstellungen; }
        }

        public static int WahlIntervallTage
        {
            get { return wahlIntervallTage; }
        }

        public static int TageBisNaechsteWahl
        {
            get { return tageBisNaechsteWahl; }
        }

        public static Partei RegierungsPartei
        {
            get
            {
                if (regierungsParteiIndex < 0 || regierungsParteiIndex >= parteien.Count)
                {
                    return null;
                }

                return parteien[regierungsParteiIndex];
            }
        }

        public static string KoalitionsName
        {
            get
            {
                if (koalition.Count <= 0)
                {
                    return "Keine Koalition";
                }

                string text = "";

                int i;
                for (i = 0; i < koalition.Count; i++)
                {
                    int parteiIndex = koalition[i];

                    if (parteiIndex >= 0 && parteiIndex < parteien.Count)
                    {
                        if (text.Length > 0)
                        {
                            text += " + ";
                        }

                        text += parteien[parteiIndex].Kurzname;
                    }
                }

                return text;
            }
        }

        public static int KoalitionsSitze
        {
            get
            {
                int summe = 0;
                int i;

                for (i = 0; i < koalition.Count; i++)
                {
                    int parteiIndex = koalition[i];

                    if (parteiIndex >= 0 && parteiIndex < parteien.Count)
                    {
                        summe += parteien[parteiIndex].Sitze;
                    }
                }

                return summe;
            }
        }

        public static void SynchronisiereSteuernAusSpiel()
        {
            EchteSpielpolitik.LeseEchteSteuernZurueck(einstellungen);
        }

        public static void SetzeWahlIntervallTage(int tage)
        {
            if (tage < 1)
            {
                tage = 1;
            }

            if (tage > 365)
            {
                tage = 365;
            }

            wahlIntervallTage = tage;

            if (tageBisNaechsteWahl > wahlIntervallTage)
            {
                tageBisNaechsteWahl = wahlIntervallTage;
            }

            if (tageBisNaechsteWahl <= 0)
            {
                tageBisNaechsteWahl = wahlIntervallTage;
            }

            StadtpolitikUI.AktualisiereUI();

            Debug.Log("[Stadtpolitik] Wahlintervall gesetzt: alle " + wahlIntervallTage + " Ingame-Tage.");
        }

        public static void IngameTageVergangen(int tage)
        {
            if (tage <= 0)
            {
                return;
            }

            if (wahlIntervallTage < 1)
            {
                wahlIntervallTage = 30;
            }

            if (tage > wahlIntervallTage * 2)
            {
                tage = wahlIntervallTage;
            }

            tageBisNaechsteWahl -= tage;

            if (tageBisNaechsteWahl <= 0)
            {
                Debug.Log("[Stadtpolitik] Automatische Wahl wird durchgefuehrt.");

                WahlDurchfuehren();

                tageBisNaechsteWahl = wahlIntervallTage;
            }
            else
            {
                StadtpolitikUI.AktualisiereUI();
            }
        }

        public static void WahlDurchfuehren()
        {
            int waehler = EinwohnerAusStadtanzeige();

            letzteWaehlerzahl = waehler;
            hausParteien.Clear();

            int i;
            for (i = 0; i < parteien.Count; i++)
            {
                parteien[i].Stimmen = 0;
                parteien[i].Sitze = 0;
            }

            if (waehler <= 0)
            {
                Debug.Log("[Stadtpolitik] 0 Einwohner laut Stadtanzeige. Wahl nicht moeglich.");
                StadtpolitikUI.AktualisiereUI();
                return;
            }

            List<ushort> wohnGebaeude = WohngebaeudeSammeln();

            if (wohnGebaeude.Count <= 0)
            {
                Debug.Log("[Stadtpolitik] Keine Wohngebaeude gefunden.");
                StadtpolitikUI.AktualisiereUI();
                return;
            }

            for (i = 0; i < wohnGebaeude.Count; i++)
            {
                ushort buildingId = wohnGebaeude[i];
                hausParteien[buildingId] = DominanteParteiFuerGebaeude(buildingId);
            }

            for (i = 0; i < waehler; i++)
            {
                ushort buildingId = wohnGebaeude[zufall.Next(0, wohnGebaeude.Count)];
                int parteiIndex = ParteiFuerGebaeudeBestimmen(buildingId);
                parteien[parteiIndex].Stimmen++;
            }

            SitzeBerechnen(gesamtSitze);
            KoalitionBilden();
            AnwendenKoalitionsprogramm();
            ErgebnisAusgeben();

            tageBisNaechsteWahl = wahlIntervallTage;

            StadtpolitikUI.AktualisiereUI();
        }

        private static int EinwohnerAusStadtanzeige()
        {
            DistrictManager districtManager = Singleton<DistrictManager>.instance;

            if (districtManager == null)
            {
                return 0;
            }

            District cityDistrict = districtManager.m_districts.m_buffer[0];

            int population = (int)cityDistrict.m_populationData.m_finalCount;

            if (population < 0)
            {
                population = 0;
            }

            return population;
        }

        private static List<ushort> WohngebaeudeSammeln()
        {
            List<ushort> result = new List<ushort>();

            BuildingManager buildingManager = Singleton<BuildingManager>.instance;

            if (buildingManager == null)
            {
                return result;
            }

            Building[] buffer = buildingManager.m_buildings.m_buffer;

            ushort i;
            for (i = 1; i < buffer.Length; i++)
            {
                Building building = buffer[i];

                if ((building.m_flags & Building.Flags.Created) == Building.Flags.None)
                {
                    continue;
                }

                BuildingInfo info = building.Info;

                if (info == null)
                {
                    continue;
                }

                if (info.m_class == null)
                {
                    continue;
                }

                if (info.m_class.m_service == ItemClass.Service.Residential)
                {
                    result.Add(i);
                }
            }

            return result;
        }

        private static int ParteiFuerGebaeudeBestimmen(ushort buildingId)
        {
            int[] gewichte = GewichteFuerGebaeude(buildingId);

            int summe = 0;
            int i;

            for (i = 0; i < gewichte.Length; i++)
            {
                summe += gewichte[i];
            }

            if (summe <= 0)
            {
                return zufall.Next(0, parteien.Count);
            }

            int wurf = zufall.Next(0, summe);
            int laufend = 0;

            for (i = 0; i < gewichte.Length; i++)
            {
                laufend += gewichte[i];

                if (wurf < laufend)
                {
                    return i;
                }
            }

            return 0;
        }

        public static int DominanteParteiFuerGebaeude(ushort buildingId)
        {
            int[] gewichte = GewichteFuerGebaeude(buildingId);

            int bestIndex = 0;
            int bestValue = -1;
            int i;

            for (i = 0; i < gewichte.Length; i++)
            {
                if (gewichte[i] > bestValue)
                {
                    bestValue = gewichte[i];
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        private static int[] GewichteFuerGebaeude(ushort buildingId)
        {
            int[] gewicht = new int[5];

            gewicht[PARTEI_GRUEN] = 20;
            gewicht[PARTEI_LIBERAL] = 20;
            gewicht[PARTEI_SOZIAL] = 20;
            gewicht[PARTEI_KONSERVATIV] = 20;
            gewicht[PARTEI_RECHTS] = 20;

            BuildingManager buildingManager = Singleton<BuildingManager>.instance;

            if (buildingManager != null)
            {
                Building building = buildingManager.m_buildings.m_buffer[buildingId];
                int level = (int)building.m_level + 1;

                if (level <= 1)
                {
                    gewicht[PARTEI_SOZIAL] += 7;
                    gewicht[PARTEI_RECHTS] += 6;
                    gewicht[PARTEI_KONSERVATIV] += 4;
                    gewicht[PARTEI_LIBERAL] -= 2;
                }
                else if (level == 2)
                {
                    gewicht[PARTEI_SOZIAL] += 5;
                    gewicht[PARTEI_KONSERVATIV] += 5;
                    gewicht[PARTEI_RECHTS] += 2;
                }
                else if (level == 3)
                {
                    gewicht[PARTEI_GRUEN] += 6;
                    gewicht[PARTEI_LIBERAL] += 7;
                    gewicht[PARTEI_KONSERVATIV] += 4;
                    gewicht[PARTEI_SOZIAL] += 2;
                }
                else
                {
                    gewicht[PARTEI_LIBERAL] += 12;
                    gewicht[PARTEI_KONSERVATIV] += 8;
                    gewicht[PARTEI_GRUEN] += 5;
                    gewicht[PARTEI_SOZIAL] -= 3;
                    gewicht[PARTEI_RECHTS] -= 2;
                }
            }

            WendeStadtgroesseAn(gewicht);
            WendeSteuernAn(gewicht);
            WendePoliciesAn(gewicht);
            WendeKoalitionsbonusAn(gewicht);
            WendeGebietstendenzAn(buildingId, gewicht);

            for (int i = 0; i < gewicht.Length; i++)
            {
                if (gewicht[i] < 1)
                {
                    gewicht[i] = 1;
                }
            }

            return gewicht;
        }

        private static void WendeStadtgroesseAn(int[] gewicht)
        {
            int ew = letzteWaehlerzahl;

            if (ew < 800)
            {
                gewicht[PARTEI_KONSERVATIV] += 6;
                gewicht[PARTEI_RECHTS] += 5;
                gewicht[PARTEI_SOZIAL] += 3;
                gewicht[PARTEI_GRUEN] -= 3;
                gewicht[PARTEI_LIBERAL] += 2;
            }
            else if (ew < 2500)
            {
                gewicht[PARTEI_SOZIAL] += 3;
                gewicht[PARTEI_KONSERVATIV] += 4;
                gewicht[PARTEI_LIBERAL] += 4;
                gewicht[PARTEI_RECHTS] += 2;
            }
            else if (ew < 7000)
            {
                gewicht[PARTEI_GRUEN] += 5;
                gewicht[PARTEI_LIBERAL] += 5;
                gewicht[PARTEI_SOZIAL] += 2;
                gewicht[PARTEI_KONSERVATIV] += 2;
            }
            else
            {
                gewicht[PARTEI_GRUEN] += 8;
                gewicht[PARTEI_LIBERAL] += 7;
                gewicht[PARTEI_SOZIAL] += 4;
                gewicht[PARTEI_RECHTS] -= 4;
            }
        }

        private static void WendeSteuernAn(int[] gewicht)
        {
            int res = einstellungen.ResidentialTax;
            int com = einstellungen.CommercialTax;
            int ind = einstellungen.IndustrialTax;
            int off = einstellungen.OfficeTax;

            if (res >= 13)
            {
                gewicht[PARTEI_SOZIAL] += 7;
                gewicht[PARTEI_GRUEN] += 3;
                gewicht[PARTEI_RECHTS] += 5;
                gewicht[PARTEI_LIBERAL] -= 8;
            }
            else if (res <= 8)
            {
                gewicht[PARTEI_LIBERAL] += 7;
                gewicht[PARTEI_KONSERVATIV] += 5;
                gewicht[PARTEI_SOZIAL] -= 3;
            }

            if (com <= 8)
            {
                gewicht[PARTEI_LIBERAL] += 10;
                gewicht[PARTEI_KONSERVATIV] += 4;
            }
            else if (com >= 13)
            {
                gewicht[PARTEI_SOZIAL] += 4;
                gewicht[PARTEI_GRUEN] += 2;
                gewicht[PARTEI_LIBERAL] -= 7;
            }

            if (ind <= 8)
            {
                gewicht[PARTEI_LIBERAL] += 7;
                gewicht[PARTEI_KONSERVATIV] += 5;
                gewicht[PARTEI_RECHTS] += 2;
            }
            else if (ind >= 13)
            {
                gewicht[PARTEI_GRUEN] += 6;
                gewicht[PARTEI_SOZIAL] += 3;
                gewicht[PARTEI_LIBERAL] -= 7;
            }

            if (off <= 8)
            {
                gewicht[PARTEI_LIBERAL] += 5;
                gewicht[PARTEI_GRUEN] += 3;
            }
            else if (off >= 13)
            {
                gewicht[PARTEI_SOZIAL] += 3;
                gewicht[PARTEI_KONSERVATIV] += 2;
            }
        }

        private static void WendePoliciesAn(int[] gewicht)
        {
            if (einstellungen.GreenMobility)
            {
                gewicht[PARTEI_GRUEN] += 10;
                gewicht[PARTEI_LIBERAL] += 1;
                gewicht[PARTEI_RECHTS] -= 3;
            }

            if (einstellungen.BusinessSubsidies)
            {
                gewicht[PARTEI_LIBERAL] += 11;
                gewicht[PARTEI_KONSERVATIV] += 4;
                gewicht[PARTEI_SOZIAL] -= 4;
            }

            if (einstellungen.SocialHousing)
            {
                gewicht[PARTEI_SOZIAL] += 7;
                gewicht[PARTEI_GRUEN] += 2;
                gewicht[PARTEI_RECHTS] -= 3;
            }

            if (einstellungen.LawAndOrder)
            {
                gewicht[PARTEI_KONSERVATIV] += 9;
                gewicht[PARTEI_RECHTS] += 7;
                gewicht[PARTEI_GRUEN] -= 2;
            }

            if (einstellungen.TraditionalValues)
            {
                gewicht[PARTEI_KONSERVATIV] += 7;
                gewicht[PARTEI_RECHTS] += 7;
                gewicht[PARTEI_LIBERAL] -= 2;
            }
        }

        private static void WendeKoalitionsbonusAn(int[] gewicht)
        {
            for (int i = 0; i < koalition.Count; i++)
            {
                int parteiIndex = koalition[i];

                if (parteiIndex >= 0 && parteiIndex < gewicht.Length)
                {
                    gewicht[parteiIndex] += 2;
                }
            }
        }

        private static void WendeGebietstendenzAn(ushort buildingId, int[] gewicht)
        {
            int wert = ((int)buildingId * 37 + 19) % 100;

            if (wert < 20)
            {
                gewicht[PARTEI_GRUEN] += 10;
            }
            else if (wert < 40)
            {
                gewicht[PARTEI_LIBERAL] += 10;
            }
            else if (wert < 60)
            {
                gewicht[PARTEI_SOZIAL] += 10;
            }
            else if (wert < 80)
            {
                gewicht[PARTEI_KONSERVATIV] += 10;
            }
            else
            {
                gewicht[PARTEI_RECHTS] += 10;
            }
        }

        private static void SitzeBerechnen(int sitze)
        {
            int gesamtStimmen = 0;

            for (int i = 0; i < parteien.Count; i++)
            {
                gesamtStimmen += parteien[i].Stimmen;
                parteien[i].Sitze = 0;
            }

            if (gesamtStimmen <= 0)
            {
                return;
            }

            int vergebeneSitze = 0;
            float[] remainders = new float[parteien.Count];

            for (int i = 0; i < parteien.Count; i++)
            {
                float exakterWert = ((float)parteien[i].Stimmen * (float)sitze) / (float)gesamtStimmen;
                int ganzeSitze = (int)Math.Floor(exakterWert);
                float rest = exakterWert - (float)ganzeSitze;

                parteien[i].Sitze = ganzeSitze;
                remainders[i] = rest;
                vergebeneSitze += ganzeSitze;
            }

            while (vergebeneSitze < sitze)
            {
                int bestIndex = 0;
                float bestRest = -1f;

                for (int i = 0; i < parteien.Count; i++)
                {
                    if (remainders[i] > bestRest)
                    {
                        bestRest = remainders[i];
                        bestIndex = i;
                    }
                }

                parteien[bestIndex].Sitze++;
                remainders[bestIndex] = -1f;
                vergebeneSitze++;
            }
        }

        private static void KoalitionBilden()
        {
            koalition.Clear();

            List<int> indices = new List<int>();

            for (int i = 0; i < parteien.Count; i++)
            {
                indices.Add(i);
            }

            indices.Sort(
                delegate(int a, int b)
                {
                    if (parteien[b].Sitze != parteien[a].Sitze)
                    {
                        return parteien[b].Sitze.CompareTo(parteien[a].Sitze);
                    }

                    return parteien[b].Stimmen.CompareTo(parteien[a].Stimmen);
                }
            );

            int sitzeSumme = 0;

            for (int i = 0; i < indices.Count; i++)
            {
                int parteiIndex = indices[i];

                koalition.Add(parteiIndex);
                sitzeSumme += parteien[parteiIndex].Sitze;

                if (sitzeSumme > gesamtSitze / 2)
                {
                    break;
                }
            }

            if (koalition.Count > 0)
            {
                regierungsParteiIndex = koalition[0];
            }
            else
            {
                regierungsParteiIndex = -1;
            }

            Debug.Log("[Stadtpolitik] Koalition gebildet: " + KoalitionsName + " mit " + KoalitionsSitze + " Sitzen.");
        }

        public static void AnwendenRegierungsprogramm()
        {
            AnwendenKoalitionsprogramm();
        }

        public static void AnwendenKoalitionsprogramm()
        {
            if (koalition.Count <= 0)
            {
                aktiveVerordnung = "Keine Koalition.";
                return;
            }

            int residential = 0;
            int commercial = 0;
            int industrial = 0;
            int office = 0;

            bool greenMobility = false;
            bool businessSubsidies = false;
            bool socialHousing = false;
            bool lawAndOrder = false;
            bool traditionalValues = false;

            for (int i = 0; i < koalition.Count; i++)
            {
                int p = koalition[i];

                if (p == PARTEI_GRUEN)
                {
                    residential += 10;
                    commercial += 11;
                    industrial += 13;
                    office += 11;

                    greenMobility = true;
                    socialHousing = true;
                }
                else if (p == PARTEI_LIBERAL)
                {
                    residential += 11;
                    commercial += 8;
                    industrial += 8;
                    office += 8;

                    businessSubsidies = true;
                }
                else if (p == PARTEI_SOZIAL)
                {
                    residential += 9;
                    commercial += 10;
                    industrial += 10;
                    office += 10;

                    greenMobility = true;
                    socialHousing = true;
                }
                else if (p == PARTEI_KONSERVATIV)
                {
                    residential += 10;
                    commercial += 10;
                    industrial += 9;
                    office += 9;

                    businessSubsidies = true;
                    lawAndOrder = true;
                    traditionalValues = true;
                }
                else if (p == PARTEI_RECHTS)
                {
                    residential += 11;
                    commercial += 10;
                    industrial += 9;
                    office += 9;

                    lawAndOrder = true;
                    traditionalValues = true;
                }
            }

            int count = koalition.Count;

            einstellungen.ResidentialTax = residential / count;
            einstellungen.CommercialTax = commercial / count;
            einstellungen.IndustrialTax = industrial / count;
            einstellungen.OfficeTax = office / count;

            einstellungen.GreenMobility = greenMobility;
            einstellungen.BusinessSubsidies = businessSubsidies;
            einstellungen.SocialHousing = socialHousing;
            einstellungen.LawAndOrder = lawAndOrder;
            einstellungen.TraditionalValues = traditionalValues;

            aktiveVerordnung = "Koalition " + KoalitionsName + " regiert mit " + KoalitionsSitze + " Sitzen.";

            EchteSpielpolitik.Anwenden(einstellungen);
            EchteSpielpolitik.LeseEchteSteuernZurueck(einstellungen);

            Debug.Log("[Stadtpolitik] Koalitionsprogramm angewendet: " + KoalitionsName);
        }

        public static void AendereSteuer(int steuerArt, int delta)
        {
            if (steuerArt == STEUER_RESIDENTIAL)
            {
                einstellungen.ResidentialTax += delta;
                einstellungen.ResidentialTax = BegrenzeSteuer(einstellungen.ResidentialTax);
            }
            else if (steuerArt == STEUER_COMMERCIAL)
            {
                einstellungen.CommercialTax += delta;
                einstellungen.CommercialTax = BegrenzeSteuer(einstellungen.CommercialTax);
            }
            else if (steuerArt == STEUER_INDUSTRIAL)
            {
                einstellungen.IndustrialTax += delta;
                einstellungen.IndustrialTax = BegrenzeSteuer(einstellungen.IndustrialTax);
            }
            else if (steuerArt == STEUER_OFFICE)
            {
                einstellungen.OfficeTax += delta;
                einstellungen.OfficeTax = BegrenzeSteuer(einstellungen.OfficeTax);
            }

            EchteSpielpolitik.Anwenden(einstellungen);
            EchteSpielpolitik.LeseEchteSteuernZurueck(einstellungen);

            Debug.Log("[Stadtpolitik] Steuer geaendert: " + HoleSteuerName(steuerArt) + " -> " + HoleSteuer(steuerArt) + "%");
        }

        private static int BegrenzeSteuer(int wert)
        {
            if (wert < 0)
            {
                wert = 0;
            }

            if (wert > 20)
            {
                wert = 20;
            }

            return wert;
        }

        public static int HoleSteuer(int steuerArt)
        {
            if (steuerArt == STEUER_RESIDENTIAL)
            {
                return einstellungen.ResidentialTax;
            }
            else if (steuerArt == STEUER_COMMERCIAL)
            {
                return einstellungen.CommercialTax;
            }
            else if (steuerArt == STEUER_INDUSTRIAL)
            {
                return einstellungen.IndustrialTax;
            }
            else if (steuerArt == STEUER_OFFICE)
            {
                return einstellungen.OfficeTax;
            }

            return 0;
        }

        public static string HoleSteuerName(int steuerArt)
        {
            if (steuerArt == STEUER_RESIDENTIAL)
            {
                return "Wohnsteuer";
            }
            else if (steuerArt == STEUER_COMMERCIAL)
            {
                return "Gewerbesteuer";
            }
            else if (steuerArt == STEUER_INDUSTRIAL)
            {
                return "Industriesteuer";
            }
            else if (steuerArt == STEUER_OFFICE)
            {
                return "Buerosteuer";
            }

            return "Unbekannt";
        }

        public static void TogglePolicy(int policyIndex)
        {
            if (policyIndex == POLICY_GREEN_MOBILITY)
            {
                einstellungen.GreenMobility = !einstellungen.GreenMobility;
            }
            else if (policyIndex == POLICY_BUSINESS_SUBSIDIES)
            {
                einstellungen.BusinessSubsidies = !einstellungen.BusinessSubsidies;
            }
            else if (policyIndex == POLICY_SOCIAL_HOUSING)
            {
                einstellungen.SocialHousing = !einstellungen.SocialHousing;
            }
            else if (policyIndex == POLICY_LAW_AND_ORDER)
            {
                einstellungen.LawAndOrder = !einstellungen.LawAndOrder;
            }
            else if (policyIndex == POLICY_TRADITIONAL_VALUES)
            {
                einstellungen.TraditionalValues = !einstellungen.TraditionalValues;
            }

            EchteSpielpolitik.Anwenden(einstellungen);
            EchteSpielpolitik.LeseEchteSteuernZurueck(einstellungen);

            Debug.Log("[Stadtpolitik] Policy geaendert: " + HolePolicyName(policyIndex) + " -> " + (HolePolicy(policyIndex) ? "AN" : "AUS"));
        }

        public static bool HolePolicy(int policyIndex)
        {
            if (policyIndex == POLICY_GREEN_MOBILITY)
            {
                return einstellungen.GreenMobility;
            }
            else if (policyIndex == POLICY_BUSINESS_SUBSIDIES)
            {
                return einstellungen.BusinessSubsidies;
            }
            else if (policyIndex == POLICY_SOCIAL_HOUSING)
            {
                return einstellungen.SocialHousing;
            }
            else if (policyIndex == POLICY_LAW_AND_ORDER)
            {
                return einstellungen.LawAndOrder;
            }
            else if (policyIndex == POLICY_TRADITIONAL_VALUES)
            {
                return einstellungen.TraditionalValues;
            }

            return false;
        }

        public static string HolePolicyName(int policyIndex)
        {
            if (policyIndex == POLICY_GREEN_MOBILITY)
            {
                return "Gruene Mobilitaet";
            }
            else if (policyIndex == POLICY_BUSINESS_SUBSIDIES)
            {
                return "Wirtschaftsfoerderung";
            }
            else if (policyIndex == POLICY_SOCIAL_HOUSING)
            {
                return "Sozialer Wohnungsbau";
            }
            else if (policyIndex == POLICY_LAW_AND_ORDER)
            {
                return "Law and Order";
            }
            else if (policyIndex == POLICY_TRADITIONAL_VALUES)
            {
                return "Traditionelle Werte";
            }

            return "Unbekannt";
        }

        public static Color32 HoleParteiFarbe(int parteiIndex)
        {
            if (parteiIndex < 0 || parteiIndex >= parteien.Count)
            {
                return new Color32(255, 255, 255, 255);
            }

            return parteien[parteiIndex].Farbe;
        }

        private static void ErgebnisAusgeben()
        {
            Debug.Log("[Stadtpolitik] Wahlergebnis:");
            Debug.Log("[Stadtpolitik] Einwohner laut Stadtanzeige: " + letzteWaehlerzahl);

            for (int i = 0; i < parteien.Count; i++)
            {
                Debug.Log(
                    "[Stadtpolitik] " +
                    parteien[i].Name +
                    ": " +
                    parteien[i].Stimmen +
                    " Stimmen, " +
                    parteien[i].Sitze +
                    " Sitze"
                );
            }

            Debug.Log("[Stadtpolitik] Koalition: " + KoalitionsName + " mit " + KoalitionsSitze + " Sitzen.");
            Debug.Log("[Stadtpolitik] Verordnung: " + aktiveVerordnung);
            Debug.Log("[Stadtpolitik] Naechste Wahl in " + tageBisNaechsteWahl + " Ingame-Tagen.");
        }
    }
}
