using System.Collections.Generic;
using TMPro;
using UnboundLib.Utils.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StatLoader
{
    /// <summary>Options pages that manage loadouts: a list, then the cards of one loadout and a button to delete it.</summary>
    internal class LoadoutOptions
    {
        private const int ButtonSize = 40;
        private const int TextSize = 30;

        private static readonly Color Warning = new Color(1f, 0.42f, 0.37f);

        private readonly GameObject list;
        private readonly GameObject details;
        private readonly Button openDetails;
        private readonly Button closeDetails;
        private readonly List<GameObject> listRows = new List<GameObject>();
        private readonly List<GameObject> detailRows = new List<GameObject>();

        private Loadout shown;

        private LoadoutOptions(GameObject optionsMenu)
        {
            // Same parent as the options, because the main menu and the pause menu have different ones.
            GameObject parent = optionsMenu.transform.parent.gameObject;
            list = MenuHandler.CreateMenu("Manage loadouts", RefreshList, optionsMenu, ButtonSize, true, true, parent);

            // One page serves every loadout. Its own button stays hidden, and the rows of the list press it.
            details = MenuHandler.CreateMenu("Loadout", RefreshDetails, list, out GameObject button, ButtonSize, true, true, parent);
            button.SetActive(false);
            openDetails = button.GetComponent<Button>();

            // The list must forget a deleted loadout, whichever way the player goes back.
            closeDetails = details.transform.Find("Group/Back").GetComponent<Button>();
            closeDetails.onClick.AddListener(RefreshList);
            GoBack goBack = details.GetComponentInChildren<GoBack>(true);
            if (goBack) { goBack.goBackEvent.AddListener(RefreshList); }
        }

        public static void AddTo(GameObject optionsMenu)
        {
            new LoadoutOptions(optionsMenu);
        }

        /// <summary>Runs each time the list opens, since loadouts are saved during games.</summary>
        private void RefreshList()
        {
            Clear(listRows);
            List<Loadout> loadouts = LoadoutStore.All();
            AddText(listRows, list, loadouts.Count > 0 ? Texts.ManageTitle : Texts.NoLoadout, ButtonSize);
            foreach (Loadout loadout in loadouts)
            {
                listRows.Add(MenuHandler.CreateButton($"{loadout.Name} ({loadout.Cards.Count})", list, () =>
                {
                    shown = loadout;
                    openDetails.onClick.Invoke();
                }, ButtonSize, true, CategoryStyle.ColorOf(loadout)));
            }
        }

        private void RefreshDetails()
        {
            Clear(detailRows);
            if (shown == null) { return; }

            MenuHandler.CreateText(shown.Name, details, out TextMeshProUGUI name, 60, true, CategoryStyle.ColorOf(shown));
            detailRows.Add(name.gameObject);
            AddText(detailRows, details, Texts.Describe(shown), TextSize);
            // Before the cards, to stay in reach when there are many.
            AddDeleteButton(shown);
            AddText(detailRows, details, Texts.CardsTitle(shown.Cards.Count), TextSize);

            detailRows.Add(CardGrid.Create(details, shown.Cards));
        }

        /// <summary>A first click asks for confirmation, a second one deletes and goes back to the list.</summary>
        private void AddDeleteButton(Loadout loadout)
        {
            TextMeshProUGUI text = null;
            bool confirming = false;
            GameObject row = MenuHandler.CreateButton(Texts.Delete, details, () =>
            {
                if (!confirming)
                {
                    confirming = true;
                    text.text = Texts.ConfirmDelete(loadout).ToUpper();
                    return;
                }
                if (!LoadoutStore.Delete(loadout))
                {
                    text.text = Texts.NotDeleted.ToUpper();
                    return;
                }
                LoadoutDraws.Forget(loadout);
                closeDetails.onClick.Invoke();
            }, ButtonSize, true, Warning);
            text = row.GetComponentInChildren<TextMeshProUGUI>();
            detailRows.Add(row);
        }

        private static void AddText(List<GameObject> rows, GameObject page, string text, int size)
        {
            rows.Add(MenuHandler.CreateText(text, page, out _, size, false));
        }

        private static void Clear(List<GameObject> rows)
        {
            foreach (GameObject row in rows) { Object.Destroy(row); }
            rows.Clear();
        }
    }
}
