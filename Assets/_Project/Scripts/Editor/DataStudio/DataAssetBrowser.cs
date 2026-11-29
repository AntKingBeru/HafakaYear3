// One Data Studio tab: every asset of one data type (create, search, duplicate, delete) next to the selected asset's inspector.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Hafaka.EditorTools
{
    public class DataAssetBrowser : VisualElement
    {
        private readonly DataCollectionDefinition _definition;
        private readonly IAssetRowPresenter _presenter;
        private readonly List<Object> _visibleAssets = new();
        private readonly TextField _newNameField;
        private readonly ToolbarSearchField _searchField;
        private readonly ListView _list;
        private readonly ScrollView _inspectorHost;
        private readonly Button _duplicateButton;
        private readonly Button _deleteButton;
        private readonly Button _pingButton;
        private Object _selected; // NOTE: Kept separately from the list so a search filter doesn't close the inspector.

        public DataAssetBrowser(DataCollectionDefinition definition, IAssetRowPresenter presenter)
        {
            _definition = definition;
            _presenter = presenter;
            style.flexGrow = 1;

            // --- Create bar ---
            var createBar = new Toolbar();
            _newNameField = new TextField
            {
                tooltip = $"Name of the new {_definition.SingularName}",
                textEdition =
                {
                    placeholder = $"New {_definition.SingularName} name…"
                },
                style =
                {
                    flexGrow = 1
                }
            };
            _newNameField.RegisterCallback<KeyDownEvent>(OnNameKeyDown, TrickleDown.TrickleDown);
            createBar.Add(_newNameField);
            createBar.Add(new ToolbarButton(CreateNew) { text = "+ Create" });
            createBar.Add(new ToolbarButton(() => DataCollectionSync.SyncAll(_definition))
                { text = "Sync list", tooltip = "Re-check the folder and update the game's list" });
            Add(createBar);

            // --- List | Inspector ---
            var split = new TwoPaneSplitView(0, 300, TwoPaneSplitViewOrientation.Horizontal);

            var left = new VisualElement
            {
                style =
                {
                    minWidth = 220
                }
            };
            _searchField = new ToolbarSearchField();
            _searchField.RegisterValueChangedCallback(_ => RefreshList());
            left.Add(_searchField);

            _list = new ListView(_visibleAssets, 22, _presenter.MakeRow, (row, i) => _presenter.BindRow(row, _visibleAssets[i]))
            {
                selectionType = SelectionType.Single,
                style =
                {
                    flexGrow = 1
                }
            };
            _list.selectionChanged += OnSelectionChanged;
            left.Add(_list);

            var actions = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row
                }
            };
            _duplicateButton = new Button(DuplicateSelected) { text = "Duplicate" };
            _deleteButton = new Button(DeleteSelected) { text = "Delete" };
            _pingButton = new Button(PingSelected) { text = "Show in Project" };
            actions.Add(_duplicateButton);
            actions.Add(_deleteButton);
            actions.Add(_pingButton);
            left.Add(actions);

            _inspectorHost = new ScrollView
            {
                style =
                {
                    paddingLeft = 8,
                    paddingRight = 8
                }
            };

            split.Add(left);
            split.Add(_inspectorHost);
            Add(split);

            // NOTE: Refresh when assets are created/deleted/renamed anywhere in the project.
            RegisterCallback<AttachToPanelEvent>(_ => { EditorApplication.projectChanged += RefreshList; RefreshList(); });
            RegisterCallback<DetachFromPanelEvent>(_ => EditorApplication.projectChanged -= RefreshList);

            ShowInspector(null);
        }

        private void RefreshList()
        {
            string search = _searchField.value?.Trim() ?? string.Empty;
            _visibleAssets.Clear();
            foreach (var asset in DataCollectionSync.LoadAssetsInFolder(_definition).Where(asset => search.Length == 0 ||
                         _presenter.GetSearchText(asset).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0))
                _visibleAssets.Add(asset);

            _list.Rebuild();

            int index = _selected ? _visibleAssets.IndexOf(_selected) : -1;
            _list.SetSelectionWithoutNotify(index >= 0 ? new[] { index } : Array.Empty<int>());

            // NOTE: The selected asset was deleted outside the tool (Unity "fake null") – close its inspector.
            if (!_selected && !ReferenceEquals(_selected, null))
                ShowInspector(null);
        }

        private void OnSelectionChanged(IEnumerable<object> selection)
        {
            Object picked = selection.Select(entry => entry as Object).FirstOrDefault();
            if (picked)
                ShowInspector(picked);
        }

        private void ShowInspector(Object asset)
        {
            _selected = asset;
            _inspectorHost.Clear();
            _duplicateButton.SetEnabled(asset);
            _deleteButton.SetEnabled(asset);
            _pingButton.SetEnabled(asset);

            if (!asset)
            {
                _inspectorHost.Add(new HelpBox(
                    $"Select a {_definition.SingularName} on the left, or type a name above and press + Create.",
                    HelpBoxMessageType.Info));
                return;
            }

            var container = new VisualElement();
            container.Add(new InspectorElement(asset));
            // NOTE: Inspector edits don't count as a project change, so the list rows (name, red color) refresh from here.
            container.TrackSerializedObjectValue(new SerializedObject(asset), _ => _list.RefreshItems());
            _inspectorHost.Add(container);
        }

        private void OnNameKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter)
                return;
            CreateNew();
            evt.StopPropagation();
        }

        private void CreateNew()
        {
            string shownName = _newNameField.value;
            if (string.IsNullOrWhiteSpace(shownName))
            {
                EditorUtility.DisplayDialog("Name needed", $"Type a name for the new {_definition.SingularName} first.", "OK");
                return;
            }

            Object created = DataAssetFactory.CreateInFolder(_definition, shownName);
            _newNameField.SetValueWithoutNotify(string.Empty);
            _searchField.SetValueWithoutNotify(string.Empty);
            SelectAndShow(created);
        }

        private void DuplicateSelected()
        {
            Object copy = DataAssetFactory.Duplicate(_selected);
            if (copy)
                SelectAndShow(copy);
        }

        private void DeleteSelected()
        {
            if (!_selected || !DataAssetFactory.ConfirmAndTrash(_selected))
                return;
            ShowInspector(null);
            RefreshList();
        }

        private void PingSelected()
        {
            if (!_selected)
                return;
            EditorGUIUtility.PingObject(_selected);
            Selection.activeObject = _selected;
        }

        private void SelectAndShow(Object asset)
        {
            _selected = asset;
            RefreshList();
            ShowInspector(asset);
            int index = _visibleAssets.IndexOf(asset);
            if (index >= 0)
                _list.ScrollToItem(index);
        }
    }
}