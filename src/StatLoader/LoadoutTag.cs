using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace StatLoader
{
    /// <summary>Banner with the name of the loadout, on the card that comes from it. Only this machine sees it.</summary>
    internal static class LoadoutTag
    {
        private const string TagName = "StatLoader Loadout Tag";

        // In the units of the card, which is 1100 x 1500 and centered on zero. The banner sits on the bottom edge.
        private static readonly Vector2 Position = new Vector2(0f, -750f);
        private static readonly Vector2 Size = new Vector2(820f, 150f);
        private const float Border = 12f;
        private const float FontSize = 88f;

        private static readonly Color Ink = new Color(0.09f, 0.078f, 0.122f);

        private static readonly AccessTools.FieldRef<CardChoice, List<GameObject>> SpawnedCards =
            AccessTools.FieldRefAccess<CardChoice, List<GameObject>>("spawnedCards");

        /// <summary>Tags the card once it is on screen. Returns true when there is nothing left to do.</summary>
        public static bool TryAdd(CardChoice choice, CardInfo card, Loadout loadout)
        {
            try
            {
                string id = CardClassifier.CardId(card);
                GameObject spawned = SpawnedCards(choice).FirstOrDefault(c => c && IdOf(c) == id);
                if (!spawned) { return false; }

                CardVisuals visuals = spawned.GetComponentInChildren<CardVisuals>();
                Transform front = visuals ? visuals.transform.Find("Canvas/Front") : null;
                if (front) { Build(front, loadout, visuals.nameText ? visuals.nameText.font : null); }
                else { Plugin.Log.LogWarning($"{id} could not be tagged: unknown card layout."); }
            }
            catch (Exception e)
            {
                // The draw matters more than the banner.
                Plugin.Log.LogError($"Loadout card not tagged: {e}");
            }
            return true;
        }

        private static void Build(Transform front, Loadout loadout, TMP_FontAsset font)
        {
            var tag = new GameObject(TagName);
            MenuParts.Picture(tag.transform, null, Vector2.zero, Size).color = Ink;
            MenuParts.Place(tag.GetComponent<RectTransform>(), front, Position, Size);

            MenuParts.Picture(tag.transform, null, Vector2.zero, Size - Vector2.one * 2f * Border).color = CategoryStyle.ColorOf(loadout);
            TextMeshProUGUI text = MenuParts.Text(tag.transform, loadout.Name.ToUpper(), Vector2.zero, Size - new Vector2(80f, 30f), FontSize, font);
            text.color = Ink;

            foreach (Transform part in tag.GetComponentsInChildren<Transform>()) { part.gameObject.layer = front.gameObject.layer; }
        }

        private static string IdOf(GameObject spawned)
        {
            CardInfo card = spawned.GetComponent<CardInfo>();
            return card ? CardClassifier.CardId(card.sourceCard ? card.sourceCard : card) : null;
        }
    }
}
