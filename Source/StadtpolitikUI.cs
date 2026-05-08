using UnityEngine;
using System.Collections.Generic;
using ColossalFramework.UI;

namespace Stadtpolitik
{
    public static class StadtpolitikUI
    {
        private static UIButton hauptButton;
        private static UIPanel hauptPanel;

        private static UILabel titelLabel;
        private static UILabel untertitelLabel;
        private static UILabel einwohnerLabel;
        private static UILabel sitzeLabel;
        private static UILabel koalitionLabel;
        private static UILabel verordnungLabel;
        private static UILabel wahlTimerLabel;

        private static UIPanel parteiPanel;
        private static UIPanel steuerPanel;
        private static UIPanel policyPanel;
        private static UIPanel wahlPanel;

        private static UISlider wahlIntervallSlider;
        private static UILabel wahlIntervallLabel;

        private static UIButton neueWahlButton;
        private static UIButton regierungsProgrammButton;
        private static UIButton overlayButton;
        private static UIButton schliessenButton;

        private static List<UILabel> parteiNameLabels = new List<UILabel>();
        private static List<UILabel> parteiStatsLabels = new List<UILabel>();
        private static List<UIPanel> parteiBarPanels = new List<UIPanel>();

        private static List<UILabel> steuerWertLabels = new List<UILabel>();
        private static List<UIButton> steuerMinusButtons = new List<UIButton>();
        private static List<UIButton> steuerPlusButtons = new List<UIButton>();

        private static List<UIButton> policyButtons = new List<UIButton>();

        public static void ErstelleUI()
        {
            EntferneUI();

            UIView view = UIView.GetAView();

            hauptButton = (UIButton)view.AddUIComponent(typeof(UIButton));
            hauptButton.text = "Politik";
            hauptButton.width = 100f;
            hauptButton.height = 34f;
            hauptButton.relativePosition = new Vector3(10f, 120f);
            hauptButton.normalBgSprite = "ButtonMenu";
            hauptButton.hoveredBgSprite = "ButtonMenuHovered";
            hauptButton.pressedBgSprite = "ButtonMenuPressed";
            hauptButton.textColor = new Color32(255, 255, 255, 255);
            hauptButton.eventClick += HauptButtonGeklickt;

            hauptPanel = (UIPanel)view.AddUIComponent(typeof(UIPanel));
            hauptPanel.width = 900f;
            hauptPanel.height = 670f;
            hauptPanel.relativePosition = new Vector3(110f, 45f);
            hauptPanel.backgroundSprite = "MenuPanel2";
            hauptPanel.color = new Color32(35, 43, 49, 245);
            hauptPanel.isVisible = false;
            hauptPanel.canFocus = true;
            hauptPanel.isInteractive = true;

            titelLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            titelLabel.text = "Stadtpolitik";
            titelLabel.textScale = 1.35f;
            titelLabel.textColor = new Color32(255, 255, 255, 255);
            titelLabel.relativePosition = new Vector3(20f, 18f);

            untertitelLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            untertitelLabel.text = "Wahlen, Koalitionen, echte Steuern, Policies und automatische Neuwahlen";
            untertitelLabel.textScale = 0.82f;
            untertitelLabel.textColor = new Color32(190, 210, 220, 255);
            untertitelLabel.relativePosition = new Vector3(22f, 48f);

            schliessenButton = (UIButton)hauptPanel.AddUIComponent(typeof(UIButton));
            schliessenButton.text = "X";
            schliessenButton.width = 32f;
            schliessenButton.height = 28f;
            schliessenButton.relativePosition = new Vector3(850f, 15f);
            schliessenButton.normalBgSprite = "ButtonMenu";
            schliessenButton.hoveredBgSprite = "ButtonMenuHovered";
            schliessenButton.pressedBgSprite = "ButtonMenuPressed";
            schliessenButton.textColor = new Color32(255, 255, 255, 255);
            schliessenButton.eventClick += SchliessenGeklickt;

            einwohnerLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            einwohnerLabel.text = "Einwohner: 0";
            einwohnerLabel.textScale = 0.9f;
            einwohnerLabel.textColor = new Color32(255, 255, 255, 255);
            einwohnerLabel.relativePosition = new Vector3(20f, 82f);

            sitzeLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            sitzeLabel.text = "Sitze: 100";
            sitzeLabel.textScale = 0.9f;
            sitzeLabel.textColor = new Color32(255, 255, 255, 255);
            sitzeLabel.relativePosition = new Vector3(20f, 106f);

            koalitionLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            koalitionLabel.text = "Koalition: -";
            koalitionLabel.textScale = 0.9f;
            koalitionLabel.textColor = new Color32(255, 255, 255, 255);
            koalitionLabel.relativePosition = new Vector3(20f, 130f);
            koalitionLabel.width = 820f;
            koalitionLabel.height = 22f;

            verordnungLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            verordnungLabel.text = "Verordnung: -";
            verordnungLabel.textScale = 0.76f;
            verordnungLabel.textColor = new Color32(210, 220, 225, 255);
            verordnungLabel.relativePosition = new Vector3(20f, 155f);
            verordnungLabel.width = 840f;
            verordnungLabel.height = 24f;
            verordnungLabel.wordWrap = false;

            wahlTimerLabel = (UILabel)hauptPanel.AddUIComponent(typeof(UILabel));
            wahlTimerLabel.text = "Naechste Wahl: -";
            wahlTimerLabel.textScale = 0.8f;
            wahlTimerLabel.textColor = new Color32(210, 220, 225, 255);
            wahlTimerLabel.relativePosition = new Vector3(20f, 178f);
            wahlTimerLabel.width = 840f;
            wahlTimerLabel.height = 20f;

            ErstelleParteiPanel();
            ErstelleSteuerPanel();
            ErstellePolicyPanel();
            ErstelleWahlPanel();
            ErstelleButtons();

            AktualisiereUI();
        }

        private static void ErstelleParteiPanel()
        {
            parteiPanel = (UIPanel)hauptPanel.AddUIComponent(typeof(UIPanel));
            parteiPanel.width = 420f;
            parteiPanel.height = 330f;
            parteiPanel.relativePosition = new Vector3(20f, 210f);
            parteiPanel.backgroundSprite = "GenericPanel";
            parteiPanel.color = new Color32(22, 28, 32, 180);

            UILabel header = (UILabel)parteiPanel.AddUIComponent(typeof(UILabel));
            header.text = "Wahlergebnis";
            header.textScale = 0.95f;
            header.textColor = new Color32(255, 255, 255, 255);
            header.relativePosition = new Vector3(12f, 10f);

            parteiNameLabels.Clear();
            parteiStatsLabels.Clear();
            parteiBarPanels.Clear();

            List<Partei> parteien = PolitikSystem.Parteien;

            int i;
            for (i = 0; i < parteien.Count; i++)
            {
                float y = 42f + (float)i * 55f;

                UILabel nameLabel = (UILabel)parteiPanel.AddUIComponent(typeof(UILabel));
                nameLabel.text = parteien[i].Name;
                nameLabel.textScale = 0.82f;
                nameLabel.textColor = new Color32(255, 255, 255, 255);
                nameLabel.relativePosition = new Vector3(12f, y);
                nameLabel.width = 380f;
                nameLabel.height = 18f;

                UIPanel barBg = (UIPanel)parteiPanel.AddUIComponent(typeof(UIPanel));
                barBg.width = 360f;
                barBg.height = 12f;
                barBg.relativePosition = new Vector3(12f, y + 20f);
                barBg.backgroundSprite = "GenericPanel";
                barBg.color = new Color32(10, 12, 14, 220);

                UIPanel bar = (UIPanel)barBg.AddUIComponent(typeof(UIPanel));
                bar.width = 1f;
                bar.height = 12f;
                bar.relativePosition = new Vector3(0f, 0f);
                bar.backgroundSprite = "GenericPanel";
                bar.color = parteien[i].Farbe;

                UILabel statsLabel = (UILabel)parteiPanel.AddUIComponent(typeof(UILabel));
                statsLabel.text = "0 Stimmen | 0.0% | 0 Sitze";
                statsLabel.textScale = 0.74f;
                statsLabel.textColor = new Color32(220, 230, 235, 255);
                statsLabel.relativePosition = new Vector3(12f, y + 34f);
                statsLabel.width = 380f;
                statsLabel.height = 18f;

                parteiNameLabels.Add(nameLabel);
                parteiStatsLabels.Add(statsLabel);
                parteiBarPanels.Add(bar);
            }
        }

        private static void ErstelleSteuerPanel()
        {
            steuerPanel = (UIPanel)hauptPanel.AddUIComponent(typeof(UIPanel));
            steuerPanel.width = 420f;
            steuerPanel.height = 155f;
            steuerPanel.relativePosition = new Vector3(460f, 210f);
            steuerPanel.backgroundSprite = "GenericPanel";
            steuerPanel.color = new Color32(22, 28, 32, 180);

            UILabel header = (UILabel)steuerPanel.AddUIComponent(typeof(UILabel));
            header.text = "Steuern";
            header.textScale = 0.95f;
            header.textColor = new Color32(255, 255, 255, 255);
            header.relativePosition = new Vector3(12f, 10f);

            UILabel hint = (UILabel)steuerPanel.AddUIComponent(typeof(UILabel));
            hint.text = "Wird an die echten Spiel-Steuern uebergeben.";
            hint.textScale = 0.68f;
            hint.textColor = new Color32(180, 200, 210, 255);
            hint.relativePosition = new Vector3(12f, 32f);
            hint.width = 390f;
            hint.height = 18f;

            steuerWertLabels.Clear();
            steuerMinusButtons.Clear();
            steuerPlusButtons.Clear();

            int i;
            for (i = 0; i < 4; i++)
            {
                float y = 56f + (float)i * 23f;

                UILabel nameLabel = (UILabel)steuerPanel.AddUIComponent(typeof(UILabel));
                nameLabel.text = PolitikSystem.HoleSteuerName(i);
                nameLabel.textScale = 0.78f;
                nameLabel.textColor = new Color32(255, 255, 255, 255);
                nameLabel.relativePosition = new Vector3(12f, y);
                nameLabel.width = 180f;

                UIButton minusButton = (UIButton)steuerPanel.AddUIComponent(typeof(UIButton));
                minusButton.name = "tax_minus_" + i;
                minusButton.text = "-";
                minusButton.width = 28f;
                minusButton.height = 19f;
                minusButton.relativePosition = new Vector3(225f, y);
                minusButton.normalBgSprite = "ButtonMenu";
                minusButton.hoveredBgSprite = "ButtonMenuHovered";
                minusButton.pressedBgSprite = "ButtonMenuPressed";
                minusButton.textColor = new Color32(255, 255, 255, 255);
                minusButton.eventClick += SteuerButtonGeklickt;

                UILabel wertLabel = (UILabel)steuerPanel.AddUIComponent(typeof(UILabel));
                wertLabel.text = "10%";
                wertLabel.textScale = 0.78f;
                wertLabel.textColor = new Color32(220, 230, 235, 255);
                wertLabel.relativePosition = new Vector3(263f, y + 2f);
                wertLabel.width = 55f;

                UIButton plusButton = (UIButton)steuerPanel.AddUIComponent(typeof(UIButton));
                plusButton.name = "tax_plus_" + i;
                plusButton.text = "+";
                plusButton.width = 28f;
                plusButton.height = 19f;
                plusButton.relativePosition = new Vector3(325f, y);
                plusButton.normalBgSprite = "ButtonMenu";
                plusButton.hoveredBgSprite = "ButtonMenuHovered";
                plusButton.pressedBgSprite = "ButtonMenuPressed";
                plusButton.textColor = new Color32(255, 255, 255, 255);
                plusButton.eventClick += SteuerButtonGeklickt;

                steuerMinusButtons.Add(minusButton);
                steuerWertLabels.Add(wertLabel);
                steuerPlusButtons.Add(plusButton);
            }
        }

        private static void ErstellePolicyPanel()
        {
            policyPanel = (UIPanel)hauptPanel.AddUIComponent(typeof(UIPanel));
            policyPanel.width = 420f;
            policyPanel.height = 160f;
            policyPanel.relativePosition = new Vector3(460f, 380f);
            policyPanel.backgroundSprite = "GenericPanel";
            policyPanel.color = new Color32(22, 28, 32, 180);

            UILabel header = (UILabel)policyPanel.AddUIComponent(typeof(UILabel));
            header.text = "Policies";
            header.textScale = 0.95f;
            header.textColor = new Color32(255, 255, 255, 255);
            header.relativePosition = new Vector3(12f, 10f);

            UILabel hint = (UILabel)policyPanel.AddUIComponent(typeof(UILabel));
            hint.text = "Politische Gruppen beeinflussen echte Stadt-Policies.";
            hint.textScale = 0.68f;
            hint.textColor = new Color32(180, 200, 210, 255);
            hint.relativePosition = new Vector3(12f, 32f);
            hint.width = 390f;
            hint.height = 18f;

            policyButtons.Clear();

            int i;
            for (i = 0; i < 5; i++)
            {
                float y = 55f + (float)i * 20f;

                UIButton policyButton = (UIButton)policyPanel.AddUIComponent(typeof(UIButton));
                policyButton.name = "policy_" + i;
                policyButton.text = PolitikSystem.HolePolicyName(i) + ": AUS";
                policyButton.width = 380f;
                policyButton.height = 18f;
                policyButton.relativePosition = new Vector3(12f, y);
                policyButton.normalBgSprite = "ButtonMenu";
                policyButton.hoveredBgSprite = "ButtonMenuHovered";
                policyButton.pressedBgSprite = "ButtonMenuPressed";
                policyButton.textScale = 0.70f;
                policyButton.textColor = new Color32(255, 255, 255, 255);
                policyButton.eventClick += PolicyButtonGeklickt;

                policyButtons.Add(policyButton);
            }
        }

        private static void ErstelleWahlPanel()
        {
            wahlPanel = (UIPanel)hauptPanel.AddUIComponent(typeof(UIPanel));
            wahlPanel.width = 860f;
            wahlPanel.height = 80f;
            wahlPanel.relativePosition = new Vector3(20f, 550f);
            wahlPanel.backgroundSprite = "GenericPanel";
            wahlPanel.color = new Color32(22, 28, 32, 180);

            UILabel header = (UILabel)wahlPanel.AddUIComponent(typeof(UILabel));
            header.text = "Automatische Wahlen";
            header.textScale = 0.9f;
            header.textColor = new Color32(255, 255, 255, 255);
            header.relativePosition = new Vector3(12f, 10f);

            wahlIntervallLabel = (UILabel)wahlPanel.AddUIComponent(typeof(UILabel));
            wahlIntervallLabel.text = "Intervall: 30 Tage";
            wahlIntervallLabel.textScale = 0.78f;
            wahlIntervallLabel.textColor = new Color32(220, 230, 235, 255);
            wahlIntervallLabel.relativePosition = new Vector3(12f, 38f);
            wahlIntervallLabel.width = 160f;

            wahlIntervallSlider = (UISlider)wahlPanel.AddUIComponent(typeof(UISlider));
            wahlIntervallSlider.width = 420f;
            wahlIntervallSlider.height = 18f;
            wahlIntervallSlider.relativePosition = new Vector3(180f, 40f);
            wahlIntervallSlider.minValue = 1f;
            wahlIntervallSlider.maxValue = 365f;
            wahlIntervallSlider.stepSize = 1f;
            wahlIntervallSlider.value = PolitikSystem.WahlIntervallTage;
            wahlIntervallSlider.tooltip = "Wahlintervall in Ingame-Tagen";
            wahlIntervallSlider.eventValueChanged += WahlIntervallSliderGeaendert;   
        }

        private static void ErstelleButtons()
        {
            neueWahlButton = (UIButton)hauptPanel.AddUIComponent(typeof(UIButton));
            neueWahlButton.text = "Neue Wahl";
            neueWahlButton.width = 150f;
            neueWahlButton.height = 34f;
            neueWahlButton.relativePosition = new Vector3(640f, 590f);
            neueWahlButton.normalBgSprite = "ButtonMenu";
            neueWahlButton.hoveredBgSprite = "ButtonMenuHovered";
            neueWahlButton.pressedBgSprite = "ButtonMenuPressed";
            neueWahlButton.textColor = new Color32(255, 255, 255, 255);
            neueWahlButton.eventClick += NeueWahlGeklickt;

            regierungsProgrammButton = (UIButton)hauptPanel.AddUIComponent(typeof(UIButton));
            regierungsProgrammButton.text = "Programm anwenden";
            regierungsProgrammButton.width = 150f;
            regierungsProgrammButton.height = 34f;
            regierungsProgrammButton.relativePosition = new Vector3(640f, 550f);
            regierungsProgrammButton.normalBgSprite = "ButtonMenu";
            regierungsProgrammButton.hoveredBgSprite = "ButtonMenuHovered";
            regierungsProgrammButton.pressedBgSprite = "ButtonMenuPressed";
            regierungsProgrammButton.textColor = new Color32(255, 255, 255, 255);
            regierungsProgrammButton.textScale = 0.72f;
            regierungsProgrammButton.eventClick += RegierungsProgrammGeklickt;

            overlayButton = (UIButton)hauptPanel.AddUIComponent(typeof(UIButton));
            overlayButton.text = "Overlay: AUS";
            overlayButton.width = 90f;
            overlayButton.height = 34f;
            overlayButton.relativePosition = new Vector3(795f, 590f);
            overlayButton.normalBgSprite = "ButtonMenu";
            overlayButton.hoveredBgSprite = "ButtonMenuHovered";
            overlayButton.pressedBgSprite = "ButtonMenuPressed";
            overlayButton.textColor = new Color32(255, 255, 255, 255);
            overlayButton.textScale = 0.78f;
            overlayButton.eventClick += OverlayButtonGeklickt;
        }

        public static void EntferneUI()
        {
            GebaeudeOverlay.SetAktiv(false);

            if (hauptButton != null)
            {
                UnityEngine.Object.Destroy(hauptButton.gameObject);
                hauptButton = null;
            }

            if (hauptPanel != null)
            {
                UnityEngine.Object.Destroy(hauptPanel.gameObject);
                hauptPanel = null;
            }

            titelLabel = null;
            untertitelLabel = null;
            einwohnerLabel = null;
            sitzeLabel = null;
            koalitionLabel = null;
            verordnungLabel = null;
            wahlTimerLabel = null;

            parteiPanel = null;
            steuerPanel = null;
            policyPanel = null;
            wahlPanel = null;
            wahlIntervallSlider = null;
            wahlIntervallLabel = null;

            neueWahlButton = null;
            regierungsProgrammButton = null;
            overlayButton = null;
            schliessenButton = null;

            parteiNameLabels.Clear();
            parteiStatsLabels.Clear();
            parteiBarPanels.Clear();

            steuerWertLabels.Clear();
            steuerMinusButtons.Clear();
            steuerPlusButtons.Clear();

            policyButtons.Clear();
        }

        private static void HauptButtonGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            if (hauptPanel != null)
            {
                hauptPanel.isVisible = !hauptPanel.isVisible;
                AktualisiereUI();
            }
        }

        private static void SchliessenGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            if (hauptPanel != null)
            {
                hauptPanel.isVisible = false;
            }
        }

        private static void NeueWahlGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            PolitikSystem.WahlDurchfuehren();
            AktualisiereUI();
        }

        private static void RegierungsProgrammGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            PolitikSystem.AnwendenKoalitionsprogramm();
            AktualisiereUI();
        }

        private static void OverlayButtonGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            bool neu = !GebaeudeOverlay.IstAktiv();
            GebaeudeOverlay.SetAktiv(neu);
            AktualisiereUI();
        }

        private static void WahlIntervallSliderGeaendert(UIComponent component, float value)
        {
            int tage = Mathf.RoundToInt(value);
            PolitikSystem.SetzeWahlIntervallTage(tage);
            AktualisiereUI();
        }

        private static void SteuerButtonGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            if (component == null)
            {
                return;
            }

            string name = component.name;

            if (name == null)
            {
                return;
            }

            int index = HoleLetzteZahl(name);

            if (index < 0 || index > 3)
            {
                return;
            }

            if (name.IndexOf("minus") >= 0)
            {
                PolitikSystem.AendereSteuer(index, -1);
            }
            else if (name.IndexOf("plus") >= 0)
            {
                PolitikSystem.AendereSteuer(index, 1);
            }

            AktualisiereUI();
        }

        private static void PolicyButtonGeklickt(UIComponent component, UIMouseEventParameter eventParam)
        {
            if (component == null)
            {
                return;
            }

            string name = component.name;

            if (name == null)
            {
                return;
            }

            int index = HoleLetzteZahl(name);

            if (index < 0 || index > 4)
            {
                return;
            }

            PolitikSystem.TogglePolicy(index);
            AktualisiereUI();
        }

        private static int HoleLetzteZahl(string text)
        {
            int pos = text.LastIndexOf("_");

            if (pos < 0)
            {
                return -1;
            }

            string zahl = text.Substring(pos + 1);

            int result = -1;

            if (int.TryParse(zahl, out result))
            {
                return result;
            }

            return -1;
        }

        public static void AktualisiereUI()
        {
            if (hauptPanel == null)
            {
                return;
            }

            int einwohner = PolitikSystem.LetzteWaehlerzahl;

            if (einwohnerLabel != null)
            {
                einwohnerLabel.text = "Einwohner laut Stadtanzeige: " + einwohner;
            }

            if (sitzeLabel != null)
            {
                sitzeLabel.text = "Sitze im Stadtrat: " + PolitikSystem.GesamtSitze;
            }

            if (koalitionLabel != null)
            {
                koalitionLabel.text = "Koalition: " + PolitikSystem.KoalitionsName + " (" + PolitikSystem.KoalitionsSitze + " Sitze)";
            }

            if (verordnungLabel != null)
            {
                verordnungLabel.text = PolitikSystem.AktiveVerordnung;
            }

            if (wahlTimerLabel != null)
            {
                wahlTimerLabel.text =
                    "Naechste Wahl in " +
                    PolitikSystem.TageBisNaechsteWahl +
                    " Tagen | Intervall: " +
                    PolitikSystem.WahlIntervallTage +
                    " Tage";
            }

            if (wahlIntervallLabel != null)
            {
                wahlIntervallLabel.text = "Intervall: " + PolitikSystem.WahlIntervallTage + " Tage";
            }

            if (wahlIntervallSlider != null)
            {
                if (Mathf.RoundToInt(wahlIntervallSlider.value) != PolitikSystem.WahlIntervallTage)
                {
                    wahlIntervallSlider.value = PolitikSystem.WahlIntervallTage;
                }
            }

            AktualisiereParteiPanel();
            AktualisiereSteuerPanel();
            AktualisierePolicyPanel();

            if (overlayButton != null)
            {
                overlayButton.text = "Overlay: " + (GebaeudeOverlay.IstAktiv() ? "AN" : "AUS");
            }
        }

        private static void AktualisiereParteiPanel()
        {
            List<Partei> parteien = PolitikSystem.Parteien;
            List<int> koalition = PolitikSystem.Koalition;
            int einwohner = PolitikSystem.LetzteWaehlerzahl;

            int i;
            for (i = 0; i < parteien.Count; i++)
            {
                float prozent = 0f;

                if (einwohner > 0)
                {
                    prozent = ((float)parteien[i].Stimmen / (float)einwohner) * 100f;
                }

                bool inKoalition = koalition.Contains(i);

                if (i < parteiNameLabels.Count)
                {
                    if (inKoalition)
                    {
                        parteiNameLabels[i].text = parteien[i].Name + "  [Koalition]";
                    }
                    else
                    {
                        parteiNameLabels[i].text = parteien[i].Name;
                    }
                }

                if (i < parteiStatsLabels.Count)
                {
                    parteiStatsLabels[i].text =
                        parteien[i].Stimmen +
                        " Stimmen | " +
                        prozent.ToString("0.0") +
                        "% | " +
                        parteien[i].Sitze +
                        " Sitze";
                }

                if (i < parteiBarPanels.Count)
                {
                    float barWidth = 360f * (prozent / 100f);

                    if (barWidth < 1f && parteien[i].Stimmen > 0)
                    {
                        barWidth = 1f;
                    }

                    parteiBarPanels[i].width = barWidth;
                    parteiBarPanels[i].color = parteien[i].Farbe;
                }
            }
        }

        private static void AktualisiereSteuerPanel()
        {
            PolitikSystem.SynchronisiereSteuernAusSpiel();
            int i;
            for (i = 0; i < 4; i++)
            {
                if (i < steuerWertLabels.Count)
                {
                    steuerWertLabels[i].text = PolitikSystem.HoleSteuer(i) + "%";
                }
            }
        }

        private static void AktualisierePolicyPanel()
        {
            int i;
            for (i = 0; i < 5; i++)
            {
                if (i < policyButtons.Count)
                {
                    bool aktiv = PolitikSystem.HolePolicy(i);
                    policyButtons[i].text = PolitikSystem.HolePolicyName(i) + ": " + (aktiv ? "AN" : "AUS");

                    if (aktiv)
                    {
                        policyButtons[i].color = new Color32(70, 130, 90, 255);
                    }
                    else
                    {
                        policyButtons[i].color = new Color32(255, 255, 255, 255);
                    }
                }
            }
        }
    }
}
