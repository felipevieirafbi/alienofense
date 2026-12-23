using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ChronoCoalition.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ChronoCoalition.Tests.PlayMode
{
    public sealed class InputAndSettingsPlayModeTests
    {
        private static readonly string[] PrefKeys =
        {
            "cc_master_volume",
            "cc_music_volume",
            "cc_sfx_volume",
            "cc_quality_index",
            "cc_joystick_mode",
            "cc_colorblind_reinforcement",
            "cc_reduced_flash",
            "cc_hud_scale",
            "cc_telemetry_opt_in",
            "cc_anon_player_id",
            "cc_anon_id_created_unix",
            "cc_selected_era_id",
            "cc_active_hero_id",
            "cc_has_launched_before"
        };

        private static readonly HashSet<string> FloatKeys = new HashSet<string>
        {
            "cc_master_volume",
            "cc_music_volume",
            "cc_sfx_volume",
            "cc_hud_scale"
        };

        private static readonly HashSet<string> IntKeys = new HashSet<string>
        {
            "cc_quality_index",
            "cc_joystick_mode",
            "cc_colorblind_reinforcement",
            "cc_reduced_flash",
            "cc_telemetry_opt_in",
            "cc_has_launched_before"
        };

        private readonly Dictionary<string, object> _savedPrefs = new Dictionary<string, object>();
        private readonly List<GameObject> _createdObjects = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            _savedPrefs.Clear();
            for (int i = 0; i < PrefKeys.Length; i++)
            {
                string key = PrefKeys[i];
                if (!PlayerPrefs.HasKey(key))
                {
                    continue;
                }

                if (FloatKeys.Contains(key))
                {
                    _savedPrefs[key] = PlayerPrefs.GetFloat(key);
                }
                else if (IntKeys.Contains(key))
                {
                    _savedPrefs[key] = PlayerPrefs.GetInt(key);
                }
                else
                {
                    _savedPrefs[key] = PlayerPrefs.GetString(key);
                }
            }
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _createdObjects.Count; i++)
            {
                if (_createdObjects[i] != null)
                {
                    Object.Destroy(_createdObjects[i]);
                }
            }
            _createdObjects.Clear();

            for (int i = 0; i < PrefKeys.Length; i++)
            {
                string key = PrefKeys[i];
                object prev;
                if (!_savedPrefs.TryGetValue(key, out prev))
                {
                    PlayerPrefs.DeleteKey(key);
                }
                else if (prev is float)
                {
                    PlayerPrefs.SetFloat(key, (float)prev);
                }
                else if (prev is int)
                {
                    PlayerPrefs.SetInt(key, (int)prev);
                }
                else
                {
                    PlayerPrefs.SetString(key, (string)prev);
                }
            }
            PlayerPrefs.Save();
        }

        private VirtualJoystickUI CreateTestJoystick(out EventSystem eventSystem)
        {
            GameObject esGo = new GameObject("TestEventSystem");
            eventSystem = esGo.AddComponent<EventSystem>();
            _createdObjects.Add(esGo);

            GameObject canvasGo = new GameObject("TestCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            _createdObjects.Add(canvasGo);

            GameObject joyGo = new GameObject("TestJoystick", typeof(RectTransform));
            joyGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = joyGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(180f, 180f);

            VirtualJoystickUI joystick = joyGo.AddComponent<VirtualJoystickUI>();
            joystick.BuildVisualsIfNeeded(null);
            return joystick;
        }

        [UnityTest]
        public IEnumerator CompositePlayerInput_TouchJoystickOverridesIdlePcAndNormalizesVector()
        {
            EventSystem es;
            VirtualJoystickUI joystick = CreateTestJoystick(out es);

            GameObject inputGo = new GameObject("TestCompositeInput");
            CompositePlayerInput input = inputGo.AddComponent<CompositePlayerInput>();
            _createdObjects.Add(inputGo);
            input.SetVirtualJoystick(joystick);

            yield return null;

            joystick.SetSyntheticVisual(new Vector2(2f, 2f), true);
            Vector2 move = input.MoveInput;
            Assert.LessOrEqual(move.magnitude, 1.001f);
            Assert.Greater(move.x, 0.65f);
            Assert.Greater(move.y, 0.65f);

            joystick.ClearSyntheticVisual();
            Assert.AreEqual(Vector2.zero, input.MoveInput);
        }

        [UnityTest]
        public IEnumerator CompositePlayerInput_OverridePriorityAndQueuedActionsConsumeOnce()
        {
            EventSystem es;
            VirtualJoystickUI joystick = CreateTestJoystick(out es);

            GameObject inputGo = new GameObject("TestCompositeInput");
            CompositePlayerInput input = inputGo.AddComponent<CompositePlayerInput>();
            _createdObjects.Add(inputGo);
            input.SetVirtualJoystick(joystick);

            yield return null;

            joystick.SetSyntheticVisual(Vector2.right, true);
            input.SetOverride(new Vector2(3f, 4f));
            Vector2 overridden = input.MoveInput;
            Assert.AreEqual(0.6f, overridden.x, 0.01f);
            Assert.AreEqual(0.8f, overridden.y, 0.01f);

            input.ClearOverride();
            Assert.AreEqual(1f, input.MoveInput.x, 0.01f);
            Assert.AreEqual(0f, input.MoveInput.y, 0.01f);

            input.QueueInteract();
            input.QueueReturn();
            input.QueueCancel();
            input.QueueSkillQ();
            input.QueueDraftChoice(2);

            Assert.IsTrue(input.InteractPressed);
            Assert.IsFalse(input.InteractPressed);
            Assert.IsTrue(input.ReturnPressed);
            Assert.IsFalse(input.ReturnPressed);
            Assert.IsTrue(input.CancelPressed);
            Assert.IsFalse(input.CancelPressed);
            Assert.IsTrue(input.SkillQPressed);
            Assert.IsFalse(input.SkillQPressed);
            Assert.AreEqual(2, input.DraftChoicePressed);
            Assert.AreEqual(0, input.DraftChoicePressed);
        }

        [UnityTest]
        public IEnumerator VirtualJoystickUI_PointerDownDragUpAndDisableResetCleanly()
        {
            EventSystem es;
            VirtualJoystickUI joystick = CreateTestJoystick(out es);

            yield return null;
            Canvas.ForceUpdateCanvases();

            Vector2 centerScreen = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            PointerEventData down = new PointerEventData(es)
            {
                pointerId = 7,
                position = centerScreen
            };
            joystick.OnPointerDown(down);
            Assert.IsTrue(joystick.IsActive);

            PointerEventData drag = new PointerEventData(es)
            {
                pointerId = 7,
                position = centerScreen + new Vector2(300f, 0f)
            };
            joystick.OnDrag(drag);
            Assert.IsTrue(joystick.IsActive);
            Assert.LessOrEqual(joystick.Value.magnitude, 1.001f);
            Assert.Greater(joystick.Value.x, 0.9f);

            PointerEventData up = new PointerEventData(es)
            {
                pointerId = 7,
                position = centerScreen
            };
            joystick.OnPointerUp(up);
            Assert.IsFalse(joystick.IsActive);
            Assert.AreEqual(Vector2.zero, joystick.Value);

            joystick.OnPointerDown(down);
            Assert.IsTrue(joystick.IsActive);
            joystick.gameObject.SetActive(false);
            Assert.IsFalse(joystick.IsActive);
            Assert.AreEqual(Vector2.zero, joystick.Value);
        }

        [UnityTest]
        public IEnumerator SettingsStore_SaveLoadRoundTripClampsValuesAndRotatesAnonId()
        {
            SettingsStore store = new SettingsStore();
            store.Load();
            store.MasterVolume = 0.42f;
            store.MusicVolume = 0.33f;
            store.SfxVolume = 0.77f;
            store.HudScale = 1.25f;
            store.JoystickMode = JoystickVisibilityMode.AlwaysShow;
            store.ColorblindReinforcement = false;
            store.ReducedFlash = true;
            store.TelemetryOptIn = false;
            store.SelectedEraId = "era_01_primitiva";
            store.ActiveHeroId = "grey";
            store.Save();

            SettingsStore reloaded = new SettingsStore();
            reloaded.Load();
            Assert.AreEqual(0.42f, reloaded.MasterVolume, 0.001f);
            Assert.AreEqual(0.33f, reloaded.MusicVolume, 0.001f);
            Assert.AreEqual(0.77f, reloaded.SfxVolume, 0.001f);
            Assert.AreEqual(1.25f, reloaded.HudScale, 0.001f);
            Assert.AreEqual(JoystickVisibilityMode.AlwaysShow, reloaded.JoystickMode);
            Assert.IsFalse(reloaded.ColorblindReinforcement);
            Assert.IsTrue(reloaded.ReducedFlash);
            Assert.IsFalse(reloaded.TelemetryOptIn);
            Assert.AreEqual("era_01_primitiva", reloaded.SelectedEraId);
            Assert.AreEqual("grey", reloaded.ActiveHeroId);

            reloaded.MasterVolume = 5f;
            reloaded.HudScale = 9f;
            reloaded.Save();
            Assert.AreEqual(1f, reloaded.MasterVolume, 0.001f);
            Assert.AreEqual(1.4f, reloaded.HudScale, 0.001f);

            reloaded.HudScale = 0.1f;
            reloaded.Save();
            Assert.AreEqual(0.8f, reloaded.HudScale, 0.001f);

            string oldId = reloaded.AnonPlayerId;
            reloaded.RotateAnonIdNow();
            Assert.AreNotEqual(oldId, reloaded.AnonPlayerId);
            Assert.IsTrue(Regex.IsMatch(reloaded.AnonPlayerId, "^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$"));

            yield return null;
        }

        [UnityTest]
        public IEnumerator SettingsStore_ShouldShowVirtualJoystickMatchesAllModes()
        {
            SettingsStore store = new SettingsStore();
            store.JoystickMode = JoystickVisibilityMode.AlwaysShow;
            Assert.IsTrue(store.ShouldShowVirtualJoystick());

            store.JoystickMode = JoystickVisibilityMode.Hidden;
            Assert.IsFalse(store.ShouldShowVirtualJoystick());

            store.JoystickMode = JoystickVisibilityMode.Auto;
            Assert.AreEqual(Application.isMobilePlatform, store.ShouldShowVirtualJoystick());

            yield return null;
        }
    }
}
