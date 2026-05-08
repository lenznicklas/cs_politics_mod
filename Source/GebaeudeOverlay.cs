using UnityEngine;
using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.UI;

namespace Stadtpolitik
{
    public static class GebaeudeOverlay
    {
        private static GameObject objekt;
        private static GebaeudeOverlayBehaviour behaviour;
        private static bool aktiv = false;

        public static void SetAktiv(bool wert)
        {
            aktiv = wert;

            if (aktiv)
            {
                if (objekt == null)
                {
                    objekt = new GameObject("Stadtpolitik GebaeudeOverlay");
                    behaviour = objekt.AddComponent<GebaeudeOverlayBehaviour>();
                }

                if (behaviour != null)
                {
                    behaviour.enabled = true;
                    behaviour.ForceUpdate();
                }
            }
            else
            {
                if (behaviour != null)
                {
                    behaviour.enabled = false;
                    behaviour.OverlayEntfernen();
                }
            }
        }

        public static bool IstAktiv()
        {
            return aktiv;
        }

        public static void Entfernen()
        {
            aktiv = false;

            if (behaviour != null)
            {
                behaviour.OverlayEntfernen();
            }

            if (objekt != null)
            {
                UnityEngine.Object.Destroy(objekt);
                objekt = null;
                behaviour = null;
            }
        }
    }

    public class GebaeudeOverlayBehaviour : MonoBehaviour
    {
        private List<UIPanel> marker = new List<UIPanel>();
        private float timer = 0f;

        public void ForceUpdate()
        {
            timer = 999f;
        }

        public void Update()
        {
            timer += Time.deltaTime;

            if (timer < 0.15f)
            {
                return;
            }

            timer = 0f;
            Aktualisieren();
        }

        public void OverlayEntfernen()
        {
            MarkerEntfernen();
        }

        private void MarkerEntfernen()
        {
            int i;

            for (i = 0; i < marker.Count; i++)
            {
                if (marker[i] != null)
                {
                    UnityEngine.Object.Destroy(marker[i].gameObject);
                }
            }

            marker.Clear();
        }

        private void Aktualisieren()
        {
            MarkerEntfernen();

            UIView view = UIView.GetAView();

            if (view == null)
            {
                return;
            }

            Camera camera = Camera.main;

            if (camera == null)
            {
                return;
            }

            BuildingManager buildingManager = Singleton<BuildingManager>.instance;

            if (buildingManager == null)
            {
                return;
            }

            Dictionary<ushort, int> hausParteien = PolitikSystem.HausParteien;

            int angezeigt = 0;

            foreach (KeyValuePair<ushort, int> eintrag in hausParteien)
            {
                if (angezeigt >= 1200)
                {
                    break;
                }

                ushort buildingId = eintrag.Key;
                int parteiIndex = eintrag.Value;

                Building building = buildingManager.m_buildings.m_buffer[buildingId];

                if ((building.m_flags & Building.Flags.Created) == Building.Flags.None)
                {
                    continue;
                }

                Vector3 worldPos = building.m_position + new Vector3(0f, 12f, 0f);
                Vector3 screenPos = camera.WorldToScreenPoint(worldPos);

                if (screenPos.z <= 0f)
                {
                    continue;
                }

                if (screenPos.x < -50f || screenPos.x > Screen.width + 50f)
                {
                    continue;
                }

                if (screenPos.y < -50f || screenPos.y > Screen.height + 50f)
                {
                    continue;
                }

                float dist = Vector3.Distance(camera.transform.position, building.m_position);

                float breite = 2500f / dist;
                float hoehe = 1900f / dist;

                if (breite < 16f)
                {
                    breite = 16f;
                }

                if (hoehe < 12f)
                {
                    hoehe = 12f;
                }

                if (breite > 70f)
                {
                    breite = 70f;
                }

                if (hoehe > 55f)
                {
                    hoehe = 55f;
                }

                UIPanel weissRand = (UIPanel)view.AddUIComponent(typeof(UIPanel));
                weissRand.width = breite + 5f;
                weissRand.height = hoehe + 5f;
                weissRand.backgroundSprite = "GenericPanel";
                weissRand.color = new Color32(255, 255, 255, 235);
                weissRand.isInteractive = false;
                weissRand.canFocus = false;
                weissRand.relativePosition = new Vector3(
                    screenPos.x - ((breite + 5f) / 2f),
                    Screen.height - screenPos.y - ((hoehe + 5f) / 2f)
                );

                UIPanel farbPanel = (UIPanel)view.AddUIComponent(typeof(UIPanel));
                farbPanel.width = breite;
                farbPanel.height = hoehe;
                farbPanel.backgroundSprite = "GenericPanel";
                farbPanel.isInteractive = false;
                farbPanel.canFocus = false;

                Color32 farbe = PolitikSystem.HoleParteiFarbe(parteiIndex);
                farbe.a = 245;
                farbPanel.color = farbe;

                farbPanel.relativePosition = new Vector3(
                    screenPos.x - (breite / 2f),
                    Screen.height - screenPos.y - (hoehe / 2f)
                );

                marker.Add(weissRand);
                marker.Add(farbPanel);

                angezeigt++;
            }
        }

        public void OnDisable()
        {
            OverlayEntfernen();
        }

        public void OnDestroy()
        {
            OverlayEntfernen();
        }
    }
}
