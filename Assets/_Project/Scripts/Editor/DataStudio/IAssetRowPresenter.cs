// How a Data Studio list shows one asset (Strategy): each data type decides its own row look and search text.
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public interface IAssetRowPresenter
    {
        // NOTE: Called once per visible row – ListView recycles rows while scrolling.
        VisualElement MakeRow();

        // NOTE: Must reset every style it sets, because a recycled row may have shown a different asset.
        void BindRow(VisualElement row, Object asset);

        string GetSearchText(Object asset);
    }
}