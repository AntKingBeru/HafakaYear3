// "Hafaka > Data Studio": one window where designers create and edit items, customer behaviors and code words.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class DataStudioWindow : EditorWindow
    {
        private readonly List<ToolbarToggle> _tabs = new();
        private readonly List<VisualElement> _pages = new();

        [MenuItem("Hafaka/Data Studio")]
        public static void Open()
        {
            var window = GetWindow<DataStudioWindow>("Data Studio");
            window.minSize = new Vector2(720, 420);
        }

        // NOTE: Builds the tab bar and one page per data type; only the selected page is shown.
        public void CreateGUI()
        {
            _tabs.Clear();
            _pages.Clear();

            var tabBar = new Toolbar();
            var pageArea = new VisualElement
            {
                style =
                {
                    flexGrow = 1
                }
            };
            rootVisualElement.Add(tabBar);
            rootVisualElement.Add(pageArea);

            AddPage(tabBar, pageArea, "Items",
                new DataAssetBrowser(DataCollectionRegistry.Items, new ItemRowPresenter()));
            AddPage(tabBar, pageArea, "Customer Behaviours",
                new DataAssetBrowser(DataCollectionRegistry.Behaviours, new BehaviourRowPresenter()));
            AddPage(tabBar, pageArea, "Code Words", new CodeWordsPanel());

            SelectPage(0);
        }

        private void AddPage(Toolbar tabBar, VisualElement pageArea, string pageTitle, VisualElement page)
        {
            int index = _pages.Count;
            var tab = new ToolbarToggle { text = pageTitle };
            tab.RegisterValueChangedCallback(_ => SelectPage(index));

            tabBar.Add(tab);
            pageArea.Add(page);
            _tabs.Add(tab);
            _pages.Add(page);
        }

        // NOTE: Tabs act like radio buttons – clicking the active tab keeps it selected.
        private void SelectPage(int selected)
        {
            for (var i = 0; i < _pages.Count; i++)
            {
                _tabs[i].SetValueWithoutNotify(i == selected);
                DataStudioStyles.SetVisible(_pages[i], i == selected);
            }
        }
    }
}