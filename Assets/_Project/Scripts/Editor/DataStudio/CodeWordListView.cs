// Readable editor for the code word pool: numbered words, "Add New Word", select-to-edit and "Remove Word" (with Undo).
using Hafaka.CodeWords;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class CodeWordListView : VisualElement
    {
        private const string WordsProperty = "words"; // NOTE: Must match CodeWordPool's serialized field.
        private const int RecommendedMinimumWords = 3;

        private static readonly Color SelectedRowColor = new(0.17f, 0.36f, 0.53f);
        private static readonly Color AlternateRowColor = new(1f, 1f, 1f, 0.04f);

        private readonly SerializedObject _pool;
        private readonly SerializedProperty _words;
        private readonly Label _header;
        private readonly TextField _newWordField;
        private readonly Label _addMessage;
        private readonly VisualElement _rows;
        private readonly TextField _selectedField;
        private readonly Button _removeButton;
        private readonly Label _editMessage;
        private readonly Label _summary;

        // NOTE: Index of the selected word, -1 = nothing selected. Clamped on every refresh (removes, undo).
        private int _selectedIndex = -1;

        public CodeWordListView(CodeWordPool pool)
        {
            _pool = new SerializedObject(pool);
            _words = _pool.FindProperty(WordsProperty);

            _header = DataStudioStyles.Title(string.Empty);
            Add(_header);
            Add(new HelpBox(
                "The supplier hands out one of these words each work day. Genuine buyers say today's word; " +
                "snitches may say an older one. Keep every word different and easy to recognise.",
                HelpBoxMessageType.Info));

            // --- Add bar ---
            var addRow = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginTop = 6
                }
            };
            _newWordField = new TextField
            {
                textEdition =
                {
                    placeholder = "Type a new code word…"
                },
                style =
                {
                    flexGrow = 1
                }
            };
            _newWordField.RegisterCallback<KeyDownEvent>(OnNewWordKeyDown, TrickleDown.TrickleDown);
            addRow.Add(_newWordField);
            addRow.Add(new Button(AddWord) { text = "Add New Word" });
            Add(addRow);
            _addMessage = DataStudioStyles.Note(string.Empty, DataStudioStyles.WarningAmber);
            Add(_addMessage);

            // --- Word list ---
            _rows = new VisualElement
            {
                style =
                {
                    marginTop = 6,
                    borderTopWidth = 1,
                    borderBottomWidth = 1,
                    borderTopColor = AlternateRowColor * 4f,
                    borderBottomColor = AlternateRowColor * 4f
                }
            };
            Add(_rows);

            // --- Selected word: rename / remove ---
            var editRow = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginTop = 6
                }
            };
            // NOTE: Delayed = saves on Enter / click-away, not on every keystroke (which would redraw and steal focus).
            _selectedField = new TextField("Selected word")
            {
                isDelayed = true,
                style =
                {
                    flexGrow = 1
                }
            };
            _selectedField.RegisterValueChangedCallback(evt => RenameSelected(evt.newValue));
            _removeButton = new Button(RemoveSelected) { text = "Remove Word" };
            editRow.Add(_selectedField);
            editRow.Add(_removeButton);
            Add(editRow);
            _editMessage = DataStudioStyles.Note(string.Empty, DataStudioStyles.WarningAmber);
            Add(_editMessage);

            _summary = DataStudioStyles.Note(string.Empty, DataStudioStyles.Muted);
            _summary.style.marginTop = 6;
            Add(_summary);

            // NOTE: Redraws on every change to the asset – our own edits, Undo/Redo, or edits made elsewhere.
            this.TrackSerializedObjectValue(_pool, _ => Refresh());
            ShowMessage(_addMessage, null);
            Refresh();
        }

        private void Refresh()
        {
            _pool.Update();
            int count = _words.arraySize;
            if (_selectedIndex >= count)
                _selectedIndex = count - 1;

            _header.text = $"Code Words ({count})";
            _rows.Clear();

            int issues = 0;
            for (var i = 0; i < count; i++)
            {
                string word = _words.GetArrayElementAtIndex(i).stringValue;
                string issue = GetIssue(word, i);
                if (issue != null)
                    issues++;
                _rows.Add(MakeRow(i, word, issue));
            }

            if (count == 0)
                _rows.Add(DataStudioStyles.Note("No words yet – type one above and press Add New Word.", DataStudioStyles.Muted));

            UpdateSelectionPanel();
                        UpdateSummary(count, issues);
        }

        private VisualElement MakeRow(int index, string word, string issue)
        {
            bool isEmpty = string.IsNullOrWhiteSpace(word);

            var row = new VisualElement
            {
                userData = index,
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    paddingLeft = 6,
                    paddingTop = 3,
                    paddingBottom = 3
                }
            };

            var number = new Label($"{index + 1}.")
            {
                style =
                {
                    width = 28,
                    marginRight = 8,
                    unityTextAlign = TextAnchor.MiddleRight,
                    color = DataStudioStyles.Muted
                }
            };

            var wordLabel = new Label(isEmpty ? "(empty)" : word)
            {
                style =
                {
                    fontSize = 13,
                    flexGrow = 1
                }
            };
            if (isEmpty)
                wordLabel.style.color = DataStudioStyles.Muted;

            row.Add(number);
            row.Add(wordLabel);
            if (issue != null)
                row.Add(DataStudioStyles.Note($"⚠ {issue}", DataStudioStyles.WarningAmber));

            row.RegisterCallback<ClickEvent>(_ => Select(index));
            ApplyRowBackground(row, index);
            return row;
        }

        // NOTE: Only restyles rows (no rebuild), so the row being clicked isn't destroyed mid-event.
        private void Select(int index)
        {
            _selectedIndex = index;
            foreach (var row in _rows.Children())
                if (row.userData is int rowIndex)
                    ApplyRowBackground(row, rowIndex);
            UpdateSelectionPanel();
        }

        private void ApplyRowBackground(VisualElement row, int index) =>
            row.style.backgroundColor = index == _selectedIndex ? SelectedRowColor
                                      : index % 2 == 1 ? AlternateRowColor
                                      : Color.clear;

        private void UpdateSelectionPanel()
        {
            bool hasSelection = _selectedIndex >= 0 && _selectedIndex < _words.arraySize;
            _selectedField.SetEnabled(hasSelection);
            _removeButton.SetEnabled(hasSelection);
            _selectedField.SetValueWithoutNotify(hasSelection ? _words.GetArrayElementAtIndex(_selectedIndex).stringValue : string.Empty);
            ShowMessage(_editMessage, null);
        }

        private void UpdateSummary(int count, int issues)
        {
            string text = count < RecommendedMinimumWords
                ? $"Tip: add at least {RecommendedMinimumWords} words – once every word has been used, they start repeating. "
                : string.Empty;
            if (issues > 0)
                text += issues == 1 ? "1 word needs attention." : $"{issues} words need attention.";

            _summary.style.color = issues > 0 ? DataStudioStyles.WarningAmber : DataStudioStyles.Muted;
            ShowMessage(_summary, text);
        }

        private void OnNewWordKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter)
                return;
            AddWord();
            evt.StopPropagation();
        }

        // NOTE: Trims the word and refuses empty words and duplicates (case-insensitive).
        private void AddWord()
        {
            string word = _newWordField.value?.Trim();
            if (string.IsNullOrEmpty(word))
            {
                ShowMessage(_addMessage, "Type a word first.");
                return;
            }

            if (IndexOfWord(word, ignoreIndex: -1) >= 0)
            {
                ShowMessage(_addMessage, $"\"{word}\" is already in the list.");
                return;
            }

            _pool.Update();
            _words.arraySize++;
            int index = _words.arraySize - 1;
            _words.GetArrayElementAtIndex(index).stringValue = word;
            _pool.ApplyModifiedProperties(); // NOTE: Records Undo, so Ctrl+Z removes it again.

            _newWordField.SetValueWithoutNotify(string.Empty);
            ShowMessage(_addMessage, null);
            _selectedIndex = index;
            Refresh();
            _newWordField.Focus();
        }

        private void RenameSelected(string newValue)
        {
            if (_selectedIndex < 0 || _selectedIndex >= _words.arraySize)
                return;

            string word = newValue?.Trim() ?? string.Empty;
            string current = _words.GetArrayElementAtIndex(_selectedIndex).stringValue;
            if (word == current)
                return;

            string problem = word.Length == 0 ? "A word can't be empty – use Remove Word to delete it."
                           : IndexOfWord(word, _selectedIndex) >= 0 ? $"\"{word}\" is already in the list."
                           : null;
            if (problem != null)
            {
                _selectedField.SetValueWithoutNotify(current); // NOTE: Revert the box to the saved word.
                ShowMessage(_editMessage, problem);
                return;
            }

            _pool.Update();
            _words.GetArrayElementAtIndex(_selectedIndex).stringValue = word;
            _pool.ApplyModifiedProperties();
            Refresh();
        }

        // NOTE: After removing, the next word is selected (clamped by Refresh), so repeated removes are quick.
        private void RemoveSelected()
        {
            if (_selectedIndex < 0 || _selectedIndex >= _words.arraySize)
                return;

            _pool.Update();
            _words.DeleteArrayElementAtIndex(_selectedIndex);
            _pool.ApplyModifiedProperties();
            Refresh();
        }

        private int IndexOfWord(string word, int ignoreIndex)
        {
            _pool.Update();
            string key = word.Trim();
            for (var i = 0; i < _words.arraySize; i++)
            {
                if (i == ignoreIndex)
                    continue;
                string other = _words.GetArrayElementAtIndex(i).stringValue?.Trim();
                if (string.Equals(other, key, System.StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private string GetIssue(string word, int index)
        {
            if (string.IsNullOrWhiteSpace(word))
                return "empty – the game skips it";
            return IndexOfWord(word, index) >= 0 ? "duplicate" : null;
        }

        private static void ShowMessage(Label label, string text)
        {
            label.text = text ?? string.Empty;
            DataStudioStyles.SetVisible(label, !string.IsNullOrEmpty(text));
        }
    }
}