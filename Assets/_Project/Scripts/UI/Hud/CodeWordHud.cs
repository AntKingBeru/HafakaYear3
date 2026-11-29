using Hafaka.Core;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class CodeWordHud : UIView
    {
        private Label _label;
        private string _word; // NOTE: Last issued word, kept so a UI reload can redraw it.

        protected override void Bind() => _label = Find<Label>("codeword-label");

        protected override void Subscribe(GameEventsRelay relay) => relay.OnCodeWordIssued.AddListener(HandleCodeWordIssued);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnCodeWordIssued.RemoveListener(HandleCodeWordIssued);

        protected override void OnBound() => Redraw();

        private void HandleCodeWordIssued(string word)
        {
            _word = word;
            Redraw();
        }

        private void Redraw() => _label.text = $"Code word: {(string.IsNullOrEmpty(_word) ? "-" : _word)}";
    }
}