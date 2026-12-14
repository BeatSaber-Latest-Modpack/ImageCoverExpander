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

        private StandardLevelDetailViewController _standardLevelViewController;
        private MainMenuViewController _mainMenuViewController;
        private bool _applied;

        private static readonly Vector3 modifiedSizeDelta = new Vector2(70.5f, 58);
        private static readonly Vector3 modifiedPositon = new Vector3(-34.4f, -56f, 0f);
        private static readonly float modifiedSkew = 0;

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
                var detailView = DetailViewAccessor(ref _standardLevelViewController);
                if (detailView == null) { return; }
                var levelBar = LevelBarAccessor(ref detailView);
                if (levelBar == null) { return; }
                var imageView = ArtworkAccessor(ref levelBar);
                if (imageView == null) { return; }

                Plugin.Log.Debug("Changing artwork for " + levelBar.name);

                var imageTransform = (RectTransform)imageView.transform;
                imageTransform.sizeDelta = modifiedSizeDelta;
                imageTransform.localPosition = modifiedPositon;
                imageTransform.SetAsFirstSibling();

                imageView.color = new Color(0.5f, 0.5f, 0.5f, 1);
                imageView.preserveAspect = false;
                FieldAccessor<ImageView, float>.Set(ref imageView, "_skew", modifiedSkew);
                imageView.SetVerticesDirty();

                // For DiTails
                var clickableImage = imageTransform.GetComponent<ClickableImage>();
                if (clickableImage != null)
                {
                    clickableImage.DefaultColor = new Color(0.5f, 0.5f, 0.5f, 1);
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
