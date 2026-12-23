using System;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public enum JoystickVisibilityMode
    {
        Auto = 0,
        AlwaysShow = 1,
        Hidden = 2
    }

    public class SettingsStore
    {
        private const string KeyMasterVolume = "cc_master_volume";
        private const string KeyMusicVolume = "cc_music_volume";
        private const string KeySfxVolume = "cc_sfx_volume";
        private const string KeyQualityIndex = "cc_quality_index";
        private const string KeyJoystickMode = "cc_joystick_mode";
        private const string KeyColorblind = "cc_colorblind_reinforcement";
        private const string KeyReducedFlash = "cc_reduced_flash";
        private const string KeyHudScale = "cc_hud_scale";
        private const string KeyTelemetryOptIn = "cc_telemetry_opt_in";
        private const string KeyAnonPlayerId = "cc_anon_player_id";
        private const string KeyAnonIdCreatedUnix = "cc_anon_id_created_unix";
        private const string KeySelectedEraId = "cc_selected_era_id";
        private const string KeyActiveHeroId = "cc_active_hero_id";
        private const string KeyHasLaunchedBefore = "cc_has_launched_before";

        public float MasterVolume = 0.85f;
        public float MusicVolume = 0.70f;
        public float SfxVolume = 0.90f;
        public int QualityIndex = 1;
        public JoystickVisibilityMode JoystickMode = JoystickVisibilityMode.Auto;
        public bool ColorblindReinforcement = true;
        public bool ReducedFlash = false;
        public float HudScale = 1.0f;
        public bool TelemetryOptIn = true;
        public string AnonPlayerId = string.Empty;
        public long AnonIdCreatedUnix;
        public string SelectedEraId = "era_01_primitiva";
        public string ActiveHeroId = "grey";
        public bool IsFirstSession;

        public event Action OnSettingsChanged;

        public void Load()
        {
            bool launchedBefore = PlayerPrefs.GetInt(KeyHasLaunchedBefore, 0) == 1;
            IsFirstSession = !launchedBefore;

            MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMasterVolume, 0.85f));
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMusicVolume, 0.70f));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeySfxVolume, 0.90f));

            int defaultQuality = Application.isMobilePlatform ? 0 : 1;
            int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
            QualityIndex = Mathf.Clamp(PlayerPrefs.GetInt(KeyQualityIndex, defaultQuality), 0, maxQuality);

            int rawJoystick = PlayerPrefs.GetInt(KeyJoystickMode, (int)JoystickVisibilityMode.Auto);
            if (rawJoystick < (int)JoystickVisibilityMode.Auto || rawJoystick > (int)JoystickVisibilityMode.Hidden)
            {
                rawJoystick = (int)JoystickVisibilityMode.Auto;
            }
            JoystickMode = (JoystickVisibilityMode)rawJoystick;

            ColorblindReinforcement = PlayerPrefs.GetInt(KeyColorblind, 1) == 1;
            ReducedFlash = PlayerPrefs.GetInt(KeyReducedFlash, 0) == 1;
            HudScale = Mathf.Clamp(PlayerPrefs.GetFloat(KeyHudScale, 1.0f), 0.8f, 1.4f);
            TelemetryOptIn = PlayerPrefs.GetInt(KeyTelemetryOptIn, 1) == 1;

            AnonPlayerId = PlayerPrefs.GetString(KeyAnonPlayerId, string.Empty);
            string unixRaw = PlayerPrefs.GetString(KeyAnonIdCreatedUnix, "0");
            if (!long.TryParse(unixRaw, out AnonIdCreatedUnix))
            {
                AnonIdCreatedUnix = 0;
            }

            if (string.IsNullOrEmpty(AnonPlayerId) || AnonIdCreatedUnix <= 0)
            {
                AnonPlayerId = Guid.NewGuid().ToString("D");
                AnonIdCreatedUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            }

            SelectedEraId = PlayerPrefs.GetString(KeySelectedEraId, "era_01_primitiva");
            if (string.IsNullOrEmpty(SelectedEraId))
            {
                SelectedEraId = "era_01_primitiva";
            }

            ActiveHeroId = PlayerPrefs.GetString(KeyActiveHeroId, "grey");
            if (string.IsNullOrEmpty(ActiveHeroId))
            {
                ActiveHeroId = "grey";
            }

            if (!launchedBefore)
            {
                PlayerPrefs.SetInt(KeyHasLaunchedBefore, 1);
                Save();
            }
        }

        public void Save()
        {
            MasterVolume = Mathf.Clamp01(MasterVolume);
            MusicVolume = Mathf.Clamp01(MusicVolume);
            SfxVolume = Mathf.Clamp01(SfxVolume);
            HudScale = Mathf.Clamp(HudScale, 0.8f, 1.4f);

            int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
            QualityIndex = Mathf.Clamp(QualityIndex, 0, maxQuality);

            PlayerPrefs.SetFloat(KeyMasterVolume, MasterVolume);
            PlayerPrefs.SetFloat(KeyMusicVolume, MusicVolume);
            PlayerPrefs.SetFloat(KeySfxVolume, SfxVolume);
            PlayerPrefs.SetInt(KeyQualityIndex, QualityIndex);
            PlayerPrefs.SetInt(KeyJoystickMode, (int)JoystickMode);
            PlayerPrefs.SetInt(KeyColorblind, ColorblindReinforcement ? 1 : 0);
            PlayerPrefs.SetInt(KeyReducedFlash, ReducedFlash ? 1 : 0);
            PlayerPrefs.SetFloat(KeyHudScale, HudScale);
            PlayerPrefs.SetInt(KeyTelemetryOptIn, TelemetryOptIn ? 1 : 0);
            PlayerPrefs.SetString(KeyAnonPlayerId, AnonPlayerId ?? string.Empty);
            PlayerPrefs.SetString(KeyAnonIdCreatedUnix, AnonIdCreatedUnix.ToString());
            PlayerPrefs.SetString(KeySelectedEraId, SelectedEraId ?? "era_01_primitiva");
            PlayerPrefs.SetString(KeyActiveHeroId, ActiveHeroId ?? "grey");
            PlayerPrefs.Save();

            if (OnSettingsChanged != null)
            {
                OnSettingsChanged.Invoke();
            }
        }

        public void RotateAnonIdNow()
        {
            AnonPlayerId = Guid.NewGuid().ToString("D");
            AnonIdCreatedUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Save();
        }

        public void ApplyQualityAndAudio()
        {
            int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
            int targetQuality = Mathf.Clamp(QualityIndex, 0, maxQuality);
            if (QualitySettings.GetQualityLevel() != targetQuality)
            {
                QualitySettings.SetQualityLevel(targetQuality, true);
            }

            AudioListener.volume = Mathf.Clamp01(MasterVolume);
        }

        public bool ShouldShowVirtualJoystick()
        {
            switch (JoystickMode)
            {
                case JoystickVisibilityMode.AlwaysShow:
                    return true;
                case JoystickVisibilityMode.Hidden:
                    return false;
                default:
                    return Application.isMobilePlatform;
            }
        }
    }
}
