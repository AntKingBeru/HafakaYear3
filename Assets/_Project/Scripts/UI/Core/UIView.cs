// Base for every UI Toolkit presenter: binds to its PanelRenderer's elements whenever the UI (re)loads, hooks buttons
// and (un)subscribes to game events. Template Method – subclasses fill in Bind / Subscribe / Unsubscribe / OnBound.
using System;
using System.Collections;
using System.Collections.Generic;
using Hafaka.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public abstract class UIView : MonoBehaviour
    {
        // NOTE: Every button hooked through BindButton, so a reload can unhook them before binding the new tree.
        private readonly List<(Button button, Action handler)> _boundButtons = new();
        private PanelRenderer _panelRenderer;
        private int _boundVersion; // NOTE: Tree version we're bound to – the callback may repeat a version we already have.
        private bool _hasMissingElements;
        private bool _isSubscribed;

        // NOTE: Root of the tree we're bound to. Replaced on every UI reload (UXML edited, renderer re-enabled).
        protected VisualElement DocumentRoot { get; private set; }
        // NOTE: true while every element this view needs exists in the current tree. Game events only arrive while true.
        protected bool IsBound { get; private set; }

        protected virtual void OnEnable()
        {
            if (!_panelRenderer)
                _panelRenderer = GetComponent<PanelRenderer>();
            // NOTE: Block BEFORE registering – the callback can fire immediately and must find the block to release.
            if (!IsBound)
                StartupGate.Block(this);
            // NOTE: Unity's documented pattern – the callback runs once the tree is built, and again on every reload.
            _panelRenderer.RegisterUIReloadCallback(HandleUIReload);
            TrySubscribe();
        }

        // NOTE: Elements and buttons stay bound while disabled – only game events stop. Re-enabling resumes without rebinding.
        protected virtual void OnDisable()
        {
            StartupGate.Release(this);
            if (_panelRenderer)
                _panelRenderer.UnregisterUIReloadCallback(HandleUIReload);
            UnsubscribeFromEvents();
        }

        // NOTE: Diagnostic only – one frame in. The first work day waits for every view anyway (StartupGate).
        private IEnumerator Start()
        {
            yield return null;
            if (!IsBound)
                Debug.LogWarning($"[{GetType().Name}] {name}'s UI still isn't loaded after the first frame – check its Panel Renderer.", this);
        }

        // NOTE: Find elements here with Find / BindButton. Runs again after every UI reload.
        protected abstract void Bind();
        protected virtual void Subscribe(GameEventsRelay relay) { }
        protected virtual void Unsubscribe(GameEventsRelay relay) { }
        // NOTE: Runs after every successful bind – draw the current state here (it may be a fresh tree mid-game).
        protected virtual void OnBound() { }

        // NOTE: Logs and flags a missing element; the view then stays inactive instead of throwing later.
        protected T Find<T>(string elementName) where T : VisualElement
        {
            T element = DocumentRoot.Q<T>(elementName);
            if (element == null)
            {
                _hasMissingElements = true;
                Debug.LogError($"[{GetType().Name}] No {typeof(T).Name} named '{elementName}' in {name}'s UXML.", this);
            }
            return element;
        }

        protected Button BindButton(string elementName, Action onClick)
        {
            Button button = Find<Button>(elementName);
            if (button == null)
                return null;
            button.clicked += onClick;
            _boundButtons.Add((button, onClick));
            return button;
        }

        protected static void SetShown(VisualElement element, bool isShown)
        {
            if (element != null)
                element.style.display = isShown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void HandleUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (IsBound && version == _boundVersion)
                return;

            // NOTE: The tree has arrived – stop holding the first work day, even if binding fails below (it logs its own error).
            StartupGate.Release(this);

            // NOTE: Nothing may touch the old tree from here on.
            UnsubscribeFromEvents();
            UnbindButtons();
            IsBound = false;
            DocumentRoot = root;

            if (root == null)
            {
                Debug.LogError($"[{GetType().Name}] {name} has no visual tree – assign Panel Settings and a Source Asset.", this);
                return;
            }

            // NOTE: The root covers the whole screen – it must never catch clicks meant for other panels.
            root.pickingMode = PickingMode.Ignore;

            _hasMissingElements = false;
            Bind();
            if (_hasMissingElements)
            {
                UnbindButtons();
                Debug.LogError($"[{GetType().Name}] The UXML is missing elements (see errors above) – view inactive until it's fixed.", this);
                return;
            }

            _boundVersion = version;
            IsBound = true;
            TrySubscribe();
            OnBound();
        }

        private void TrySubscribe()
        {
            if (_isSubscribed || !IsBound || !isActiveAndEnabled)
                return;
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
            {
                Debug.LogError($"[{GetType().Name}] GameEventsRelay missing.", this);
                return;
            }
            Subscribe(relay);
            _isSubscribed = true;
        }

        private void UnsubscribeFromEvents()
        {
            if (!_isSubscribed)
                return;
            _isSubscribed = false;
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                Unsubscribe(relay);
        }

        private void UnbindButtons()
        {
            foreach (var (button, handler) in _boundButtons)
                button.clicked -= handler;
            _boundButtons.Clear();
        }
    }
}