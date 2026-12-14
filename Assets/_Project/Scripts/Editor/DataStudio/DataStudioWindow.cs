using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class DataStudioWindow : EditorWindow
    {
        private const int ItemsPage = 0;
        private const int CustomersPage = 1;

        private readonly List<ToolbarToggle> _tabs = new();
        private readonly List<VisualElement> _pages = new();
        private int _startPage;

        [MenuItem("Hafaka/Data Studio")]
        public static void Open() => OpenAt(ItemsPage);

        [MenuItem("Hafaka/Customer Studio")]
        public static void OpenCustomerStudio() => OpenAt(CustomersPage);
        
        private static void OpenAt(int page)
        {
            var window = GetWindow<DataStudioWindow>("Data Studio");
            window.minSize = new Vector2(760, 460);
            window._startPage = page;
            if (window._pages.Count > 0)
                window.SelectPage(page);
        }
        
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
            AddPage(tabBar, pageArea, "Customers",
                new DataAssetBrowser(DataCollectionRegistry.Customers, new CustomerRowPresenter()));
            AddPage(tabBar, pageArea, "Code Words", new CodeWordsPanel());

            SelectPage(Mathf.Clamp(_startPage, 0, _pages.Count - 1));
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