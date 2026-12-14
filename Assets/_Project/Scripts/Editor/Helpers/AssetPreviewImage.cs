using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public class AssetPreviewImage : Image
    {
        private const int MaxTries = 50;

        private Object _asset;
        private int _tries;
        private IVisualElementScheduledItem _poll;

        public AssetPreviewImage(float side)
        {
            style.width = side;
            style.height = side;
            style.alignSelf = Align.Center;
            scaleMode = ScaleMode.ScaleToFit;
        }

        public void Show(Object asset)
        {
            _poll?.Pause();
            _asset = asset;
            _tries = 0;
            image = null;
            DataStudioStyles.SetVisible(this, asset);
            if (!asset)
                return;

            _poll = schedule.Execute(Poll).Every(100);
        }

        private void Poll()
        {
            if (!_asset)
            {
                _poll.Pause();
                return;
            }

            Texture2D preview = AssetPreview.GetAssetPreview(_asset);
            if (!preview && ++_tries < MaxTries)
                return;

            image = preview ? preview : AssetPreview.GetMiniThumbnail(_asset);
            _poll.Pause();
        }
    }
}