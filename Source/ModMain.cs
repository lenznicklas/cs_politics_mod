using ICities;
using UnityEngine;
using System;
using ColossalFramework;

namespace Stadtpolitik
{
    public class ModInfo : IUserMod
    {
        public string Name
        {
            get { return "Stadtpolitik"; }
        }

        public string Description
        {
            get
            {
                return "Parteien, Wahlen, Koalitionen, echte Steuern, Policies, automatische Wahlen und Gebaeude-Overlay.";
            }
        }
    }

    public class StadtpolitikLoading : LoadingExtensionBase
    {
        private static GameObject autoWahlObjekt;

        public override void OnLevelLoaded(LoadMode mode)
        {
            if (mode == LoadMode.NewGame || mode == LoadMode.LoadGame)
            {
                PolitikSystem.Initialisiere();
                PolitikSystem.WahlDurchfuehren();
                StadtpolitikUI.ErstelleUI();

                StarteAutoWahlBehaviour();

                Debug.Log("[Stadtpolitik] Mod geladen.");
            }
        }

        public override void OnLevelUnloading()
        {
            StadtpolitikUI.EntferneUI();
            GebaeudeOverlay.Entfernen();
            StoppeAutoWahlBehaviour();

            Debug.Log("[Stadtpolitik] Mod entladen.");
        }

        private static void StarteAutoWahlBehaviour()
        {
            StoppeAutoWahlBehaviour();

            autoWahlObjekt = new GameObject("Stadtpolitik AutoWahl");
            autoWahlObjekt.AddComponent<StadtpolitikAutoWahlBehaviour>();
        }

        private static void StoppeAutoWahlBehaviour()
        {
            if (autoWahlObjekt != null)
            {
                UnityEngine.Object.Destroy(autoWahlObjekt);
                autoWahlObjekt = null;
            }
        }
    }

    public class StadtpolitikAutoWahlBehaviour : MonoBehaviour
    {
        private DateTime letzterTag = DateTime.MinValue;
        private float timer = 0f;

        public void Update()
        {
            timer += Time.deltaTime;

            if (timer < 1f)
            {
                return;
            }

            timer = 0f;

            SimulationManager simulationManager = Singleton<SimulationManager>.instance;

            if (simulationManager == null)
            {
                return;
            }

            DateTime aktuelleZeit = simulationManager.m_currentGameTime;
            DateTime aktuellerTag = aktuelleZeit.Date;

            if (letzterTag == DateTime.MinValue)
            {
                letzterTag = aktuellerTag;
                return;
            }

            if (aktuellerTag > letzterTag)
            {
                int tage = (aktuellerTag - letzterTag).Days;

                if (tage < 1)
                {
                    tage = 1;
                }

                if (tage > 30)
                {
                    tage = 30;
                }

                letzterTag = aktuellerTag;

                PolitikSystem.IngameTageVergangen(tage);
            }
        }

        public void OnDestroy()
        {
            letzterTag = DateTime.MinValue;
        }
    }
}
