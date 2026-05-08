using UnityEngine;
using System;
using System.Reflection;
using ColossalFramework;

namespace Stadtpolitik
{
    public static class EchteSpielpolitik
    {
        public static void Anwenden(PolitikEinstellungen einstellungen)
        {
            SetzeEchteSteuern(einstellungen);
            SetzeEchtePolicies(einstellungen);
            LeseEchteSteuernZurueck(einstellungen);
        }

        public static void LeseEchteSteuernZurueck(PolitikEinstellungen e)
        {
            int res = LeseSteuer(ItemClass.Service.Residential, ItemClass.SubService.ResidentialLow, ItemClass.Level.Level1);
            int com = LeseSteuer(ItemClass.Service.Commercial, ItemClass.SubService.CommercialLow, ItemClass.Level.Level1);
            int ind = LeseSteuer(ItemClass.Service.Industrial, ItemClass.SubService.IndustrialGeneric, ItemClass.Level.Level1);
            int off = LeseSteuer(ItemClass.Service.Office, ItemClass.SubService.OfficeGeneric, ItemClass.Level.Level1);

            if (res >= 0)
            {
                e.ResidentialTax = res;
            }

            if (com >= 0)
            {
                e.CommercialTax = com;
            }

            if (ind >= 0)
            {
                e.IndustrialTax = ind;
            }

            if (off >= 0)
            {
                e.OfficeTax = off;
            }

            Debug.Log(
                "[Stadtpolitik] Steuern aus Spiel synchronisiert: " +
                "Wohnen " + e.ResidentialTax + "%, " +
                "Gewerbe " + e.CommercialTax + "%, " +
                "Industrie " + e.IndustrialTax + "%, " +
                "Buero " + e.OfficeTax + "%"
            );
        }

        private static int LeseSteuer(ItemClass.Service service, ItemClass.SubService subService, ItemClass.Level level)
        {
            try
            {
                EconomyManager economyManager = Singleton<EconomyManager>.instance;

                if (economyManager == null)
                {
                    return -1;
                }

                MethodInfo[] methods = typeof(EconomyManager).GetMethods(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic
                );

                int i;
                for (i = 0; i < methods.Length; i++)
                {
                    MethodInfo method = methods[i];

                    if (method.Name != "GetTaxRate")
                    {
                        continue;
                    }

                    ParameterInfo[] parameter = method.GetParameters();

                    object[] args = BaueGetTaxRateArgumente(parameter, service, subService, level);

                    if (args == null)
                    {
                        continue;
                    }

                    object result = method.Invoke(economyManager, args);

                    if (result == null)
                    {
                        continue;
                    }

                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Debug.Log("[Stadtpolitik] Fehler beim Lesen echter Steuer: " + ex.Message);
            }

            return -1;
        }

        private static object[] BaueGetTaxRateArgumente(ParameterInfo[] parameter, ItemClass.Service service, ItemClass.SubService subService, ItemClass.Level level)
        {
            object[] args = new object[parameter.Length];

            int i;
            for (i = 0; i < parameter.Length; i++)
            {
                Type t = parameter[i].ParameterType;

                if (t == typeof(ItemClass.Service))
                {
                    args[i] = service;
                }
                else if (t == typeof(ItemClass.SubService))
                {
                    args[i] = subService;
                }
                else if (t == typeof(ItemClass.Level))
                {
                    args[i] = level;
                }
                else
                {
                    return null;
                }
            }

            return args;
        }

        private static void SetzeEchteSteuern(PolitikEinstellungen e)
        {
            SetzeSteuergruppe(ItemClass.Service.Residential, ItemClass.SubService.ResidentialLow, e.ResidentialTax, "Wohnsteuer Low");
            SetzeSteuergruppe(ItemClass.Service.Residential, ItemClass.SubService.ResidentialHigh, e.ResidentialTax, "Wohnsteuer High");

            SetzeSteuergruppe(ItemClass.Service.Commercial, ItemClass.SubService.CommercialLow, e.CommercialTax, "Gewerbesteuer Low");
            SetzeSteuergruppe(ItemClass.Service.Commercial, ItemClass.SubService.CommercialHigh, e.CommercialTax, "Gewerbesteuer High");

            SetzeSteuergruppe(ItemClass.Service.Industrial, ItemClass.SubService.IndustrialGeneric, e.IndustrialTax, "Industriesteuer Generic");
            SetzeSteuergruppe(ItemClass.Service.Industrial, ItemClass.SubService.IndustrialForestry, e.IndustrialTax, "Industriesteuer Forestry");
            SetzeSteuergruppe(ItemClass.Service.Industrial, ItemClass.SubService.IndustrialFarming, e.IndustrialTax, "Industriesteuer Farming");
            SetzeSteuergruppe(ItemClass.Service.Industrial, ItemClass.SubService.IndustrialOil, e.IndustrialTax, "Industriesteuer Oil");
            SetzeSteuergruppe(ItemClass.Service.Industrial, ItemClass.SubService.IndustrialOre, e.IndustrialTax, "Industriesteuer Ore");

            SetzeSteuergruppe(ItemClass.Service.Office, ItemClass.SubService.OfficeGeneric, e.OfficeTax, "Buerosteuer");
            SetzeSteuergruppe(ItemClass.Service.Office, ItemClass.SubService.OfficeHightech, e.OfficeTax, "Buerosteuer Hightech");
        }

        private static void SetzeSteuergruppe(ItemClass.Service service, ItemClass.SubService subService, int wert, string logName)
        {
            SetzeSteuer(service, subService, ItemClass.Level.Level1, wert, logName + " L1");
            SetzeSteuer(service, subService, ItemClass.Level.Level2, wert, logName + " L2");
            SetzeSteuer(service, subService, ItemClass.Level.Level3, wert, logName + " L3");
            SetzeSteuer(service, subService, ItemClass.Level.Level4, wert, logName + " L4");
            SetzeSteuer(service, subService, ItemClass.Level.Level5, wert, logName + " L5");
        }

        private static void SetzeSteuer(ItemClass.Service service, ItemClass.SubService subService, ItemClass.Level level, int wert, string logName)
        {
            try
            {
                EconomyManager economyManager = Singleton<EconomyManager>.instance;

                if (economyManager == null)
                {
                    Debug.Log("[Stadtpolitik] EconomyManager nicht gefunden.");
                    return;
                }

                bool erfolgreich = VersucheSetTaxRateMethode(economyManager, service, subService, level, wert);

                if (erfolgreich)
                {
                    Debug.Log("[Stadtpolitik] Echte Steuer gesetzt: " + logName + " -> " + wert + "%");
                }
                else
                {
                    Debug.Log("[Stadtpolitik] Steuer konnte nicht echt gesetzt werden: " + logName);
                }
            }
            catch (Exception ex)
            {
                Debug.Log("[Stadtpolitik] Fehler beim Setzen echter Steuer " + logName + ": " + ex.Message);
            }
        }

        private static bool VersucheSetTaxRateMethode(EconomyManager economyManager, ItemClass.Service service, ItemClass.SubService subService, ItemClass.Level level, int wert)
        {
            MethodInfo[] methods = typeof(EconomyManager).GetMethods(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic
            );

            int i;
            for (i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];

                if (method.Name != "SetTaxRate")
                {
                    continue;
                }

                ParameterInfo[] parameter = method.GetParameters();
                object[] args = BaueSetTaxRateArgumente(parameter, service, subService, level, wert);

                if (args == null)
                {
                    continue;
                }

                try
                {
                    method.Invoke(economyManager, args);
                    return true;
                }
                catch
                {
                }
            }

            return false;
        }

        private static object[] BaueSetTaxRateArgumente(ParameterInfo[] parameter, ItemClass.Service service, ItemClass.SubService subService, ItemClass.Level level, int wert)
        {
            object[] args = new object[parameter.Length];

            int i;
            for (i = 0; i < parameter.Length; i++)
            {
                Type t = parameter[i].ParameterType;

                if (t == typeof(ItemClass.Service))
                {
                    args[i] = service;
                }
                else if (t == typeof(ItemClass.SubService))
                {
                    args[i] = subService;
                }
                else if (t == typeof(ItemClass.Level))
                {
                    args[i] = level;
                }
                else if (t == typeof(int))
                {
                    args[i] = wert;
                }
                else if (t == typeof(byte))
                {
                    args[i] = (byte)wert;
                }
                else if (t == typeof(uint))
                {
                    args[i] = (uint)wert;
                }
                else
                {
                    return null;
                }
            }

            return args;
        }

        private static void SetzeEchtePolicies(PolitikEinstellungen e)
        {
            SetzePolicy("Recycling", e.GreenMobility);
            SetzePolicy("ParksAndRecreation", e.GreenMobility);
            SetzePolicy("HighTechHousing", e.GreenMobility);

            SetzePolicy("SmallBusinessEnthusiast", e.BusinessSubsidies);
            SetzePolicy("BigBusinessBenefactor", e.BusinessSubsidies);

            SetzePolicy("EducationBoost", e.SocialHousing);
            SetzePolicy("FreePublicTransport", e.SocialHousing);

            SetzePolicy("SmokeDetectorDistribution", e.LawAndOrder);

            SetzePolicy("RecreationalUse", !e.TraditionalValues);
        }

        private static void SetzePolicy(string policyName, bool aktiv)
        {
            try
            {
                DistrictManager districtManager = Singleton<DistrictManager>.instance;

                if (districtManager == null)
                {
                    return;
                }

                District district = districtManager.m_districts.m_buffer[0];
                object districtBox = district;

                FieldInfo districtPoliciesField = typeof(District).GetField(
                    "m_policies",
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic
                );

                if (districtPoliciesField == null)
                {
                    districtPoliciesField = typeof(District).GetField(
                        "m_districtPolicies",
                        BindingFlags.Instance |
                        BindingFlags.Public |
                        BindingFlags.NonPublic
                    );
                }

                if (districtPoliciesField == null)
                {
                    Debug.Log("[Stadtpolitik] Policy-Feld im District nicht gefunden.");
                    return;
                }

                object policiesBox = districtPoliciesField.GetValue(districtBox);

                if (policiesBox == null)
                {
                    return;
                }

                FieldInfo policyBitsField = policiesBox.GetType().GetField(
                    "m_policies",
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic
                );

                if (policyBitsField == null)
                {
                    Debug.Log("[Stadtpolitik] Policy-Bitfeld nicht gefunden.");
                    return;
                }

                Type enumType = policyBitsField.FieldType;

                object policyValue;

                try
                {
                    policyValue = Enum.Parse(enumType, policyName);
                }
                catch
                {
                    Debug.Log("[Stadtpolitik] Policy existiert in dieser Spielversion nicht: " + policyName);
                    return;
                }

                ulong current = Convert.ToUInt64(policyBitsField.GetValue(policiesBox));
                ulong flag = Convert.ToUInt64(policyValue);

                if (aktiv)
                {
                    current = current | flag;
                }
                else
                {
                    current = current & ~flag;
                }

                object newEnumValue = Enum.ToObject(enumType, current);
                policyBitsField.SetValue(policiesBox, newEnumValue);

                districtPoliciesField.SetValue(districtBox, policiesBox);
                districtManager.m_districts.m_buffer[0] = (District)districtBox;

                Debug.Log("[Stadtpolitik] Echte Policy gesetzt: " + policyName + " -> " + (aktiv ? "AN" : "AUS"));
            }
            catch (Exception ex)
            {
                Debug.Log("[Stadtpolitik] Fehler beim Setzen echter Policy " + policyName + ": " + ex.Message);
            }
        }
    }
}
