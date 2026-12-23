using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using ChronoCoalition.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public class SceneFlowController : MonoBehaviour
    {
        private const float FadeOutDuration = 0.22f;
        private const float FadeInDuration = 0.25f;

        private Canvas _overlayCanvas;
        private CanvasGroup _canvasGroup;
        private Image _overlayImage;

        public bool IsTransitioning { get; private set; }
        public float LastLoadTimeMs { get; private set; }
        public Dictionary<string, float> LoadTimesMsByScene { get; } = new Dictionary<string, float>();

        public event Action<string> OnSceneLoadStarted;
        public event Action<string, float> OnSceneLoaded;

        private void Awake()
        {
            EnsureOverlay();
        }

        public void LoadScene(string sceneName, Action onLoaded = null)
        {
            if (string.IsNullOrEmpty(sceneName) || IsTransitioning)
            {
                return;
            }

            EnsureOverlay();
            StartCoroutine(LoadSceneRoutine(sceneName, onLoaded));
        }

        public void SetImmediateBlack(bool isBlack)
        {
            EnsureOverlay();
            _canvasGroup.alpha = isBlack ? 1f : 0f;
            _canvasGroup.blocksRaycasts = isBlack;
        }

        private void EnsureOverlay()
        {
            if (_overlayCanvas != null)
            {
                return;
            }

            GameObject canvasGo = new GameObject("SceneFadeOverlay");
            canvasGo.transform.SetParent(transform, false);

            _overlayCanvas = canvasGo.AddComponent<Canvas>();
            _overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _overlayCanvas.sortingOrder = 999;

            _canvasGroup = canvasGo.AddComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;

            GameObject imgGo = new GameObject("FadeCurtain");
            imgGo.transform.SetParent(canvasGo.transform, false);

            RectTransform rt = imgGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            _overlayImage = imgGo.AddComponent<Image>();
            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(BiblePalette.BgNightHex, out r, out g, out b);
            _overlayImage.color = new Color(r, g, b, 1f);
            _overlayImage.raycastTarget = true;
        }

        private IEnumerator LoadSceneRoutine(string sceneName, Action onLoaded)
        {
            IsTransitioning = true;
            Time.timeScale = 1f;
            _canvasGroup.blocksRaycasts = true;

            if (OnSceneLoadStarted != null)
            {
                OnSceneLoadStarted.Invoke(sceneName);
            }

            yield return FadeRoutine(0f, 1f, FadeOutDuration);

            Stopwatch sw = Stopwatch.StartNew();
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (op == null)
            {
                sw.Stop();
                UnityEngine.Debug.LogError("[SceneFlow] Nao foi possivel carregar cena: " + sceneName);
                yield return FadeRoutine(1f, 0f, FadeInDuration);
                _canvasGroup.blocksRaycasts = false;
                IsTransitioning = false;
                yield break;
            }

            while (!op.isDone)
            {
                yield return null;
            }

            sw.Stop();
            float elapsedMs = (float)sw.Elapsed.TotalMilliseconds;
            LastLoadTimeMs = elapsedMs;
            LoadTimesMsByScene[sceneName] = elapsedMs;

            Time.timeScale = 1f;

            // Allow one frame for Awake/Start and layout setup behind curtain.
            yield return null;

            if (onLoaded != null)
            {
                try
                {
                    onLoaded.Invoke();
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                }
            }

            if (OnSceneLoaded != null)
            {
                OnSceneLoaded.Invoke(sceneName, elapsedMs);
            }

            yield return FadeRoutine(1f, 0f, FadeInDuration);

            _canvasGroup.blocksRaycasts = false;
            IsTransitioning = false;
        }

        private IEnumerator FadeRoutine(float from, float to, float duration)
        {
            if (duration <= 0.001f)
            {
                _canvasGroup.alpha = to;
                yield break;
            }

            float elapsed = 0f;
            _canvasGroup.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                float t = Mathf.Clamp01(elapsed / duration);
                float smooth = t * t * (3f - 2f * t);
                _canvasGroup.alpha = Mathf.Lerp(from, to, smooth);
                yield return null;
            }

            _canvasGroup.alpha = to;
        }
    }
}
