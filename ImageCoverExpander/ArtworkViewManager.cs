using System;
using Zenject;
using HMUI;
using UnityEngine;
using IPA.Utilities;
using BeatSaberMarkupLanguage.Components;

namespace ImageCoverExpander
{
    public class ArtworkViewManager : IInitializable, IDisposable
    {
        private static readonly FieldAccessor<StandardLevelDetailViewController, StandardLevelDetailView>.Accessor DetailViewAccessor =
            FieldAccessor<StandardLevelDetailViewController, StandardLevelDetailView>.GetAccessor("_standardLevelDetailView");
        private static readonly FieldAccessor<StandardLevelDetailView, LevelBar>.Accessor LevelBarAccessor =
            FieldAccessor<StandardLevelDetailView, LevelBar>.GetAccessor("_levelBar");
        private static readonly FieldAccessor<LevelBar, ImageView>.Accessor ArtworkAccessor =
            FieldAccessor<LevelBar, ImageView>.GetAccessor("_songArtworkImageView");
        private static readonly FieldAccessor<ImageView, float>.Accessor SkewAccessor =
            FieldAccessor<ImageView, float>.GetAccessor("_skew");

        private static readonly Vector2 ModifiedSizeDelta = new Vector2(70.5f, 58f);
        private static readonly Vector3 ModifiedPosition = new Vector3(-34.4f, -56f, 0f);
        private static readonly Color DimmedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

        private readonly StandardLevelDetailViewController _standardLevelViewController;
        private readonly MainMenuViewController _mainMenuViewController;
        private bool _applied;

        public ArtworkViewManager(StandardLevelDetailViewController standardLevelDetailViewController, MainMenuViewController mainMenuViewController)
        {
            _standardLevelViewController = standardLevelDetailViewController;
            _mainMenuViewController = mainMenuViewController;
        }

        public void Initialize()
        {
            _mainMenuViewController.didFinishEvent += OnDidFinishEvent;
        }

        public void Dispose()
        {
            _mainMenuViewController.didFinishEvent -= OnDidFinishEvent;
        }

        private void OnDidFinishEvent(MainMenuViewController _, MainMenuViewController.MenuButton __)
        {
            if (_applied) { return; }
            try
            {
                var controller = _standardLevelViewController;
                var detailView = DetailViewAccessor(ref controller);
                if (detailView == null) { return; }
                var levelBar = LevelBarAccessor(ref detailView);
                if (levelBar == null) { return; }
                var imageView = ArtworkAccessor(ref levelBar);
                if (imageView == null) { return; }

                Plugin.Log.Debug("Changing artwork for " + levelBar.name);

                var imageTransform = (RectTransform)imageView.transform;
                imageTransform.sizeDelta = ModifiedSizeDelta;
                imageTransform.localPosition = ModifiedPosition;
                imageTransform.SetAsFirstSibling();

                imageView.color = DimmedColor;
                imageView.preserveAspect = false;
                SkewAccessor(ref imageView) = 0f;
                imageView.SetVerticesDirty();

                // For DiTails
                var clickableImage = imageView.GetComponent<ClickableImage>();
                if (clickableImage != null)
                {
                    clickableImage.DefaultColor = DimmedColor;
                }

                _applied = true;
            }
            catch (Exception e)
            {
                Plugin.Log.Error("Error changing artwork fields");
                Plugin.Log.Error(e);
            }
        }
    }
}
