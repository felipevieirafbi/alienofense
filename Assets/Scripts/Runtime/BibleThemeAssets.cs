using ChronoCoalition.Core;
using TMPro;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    [CreateAssetMenu(fileName = "BibleThemeAssets", menuName = "Chrono Coalition/Bible Theme Assets")]
    public class BibleThemeAssets : ScriptableObject
    {
        public Sprite LogoOfficial;
        public Sprite KeyArtNoLogo;

        [Tooltip("6 sprites das gemas em ordem horária 12h -> 10h (Hexagon, Triangle, Teardrop, Square, Oval, Diamond).")]
        public Sprite[] GemSprites = new Sprite[6];

        public Sprite PanelFrameSprite;
        public Sprite ButtonSprite;
        public Sprite ButtonObsidianGoldSprite;
        public Sprite ButtonPrimaryGoldSprite;
        public Sprite BadgePillSprite;
        public Sprite CircleSprite;

        [Tooltip("6 retratos RGBA recortados dos heróis em ordem horária 12h -> 10h (Grey, Reptiliano, Arcturiano, Anunaki, Mantis, Nórdico).")]
        public Sprite[] HeroPortraits = new Sprite[6];

        public TMP_FontAsset DisplayFont;
        public TMP_FontAsset BodyFont;

        private static BibleThemeAssets _cached;

        public Sprite GetHeroPortrait(int raceIndex)
        {
            if (HeroPortraits == null || HeroPortraits.Length == 0)
            {
                return null;
            }

            int idx = Mathf.Clamp(raceIndex, 0, HeroPortraits.Length - 1);
            return HeroPortraits[idx];
        }

        public Sprite GetGemSprite(GemShape shape)
        {
            if (GemSprites == null || GemSprites.Length == 0)
            {
                return null;
            }

            int idx = (int)shape;
            if (idx >= 0 && idx < GemSprites.Length)
            {
                return GemSprites[idx];
            }

            return GemSprites[0];
        }

        public static BibleThemeAssets Load()
        {
            if (_cached == null)
            {
                _cached = Resources.Load<BibleThemeAssets>("BibleThemeAssets");
            }

            return _cached;
        }

        public static void ClearCache()
        {
            _cached = null;
        }
    }
}
