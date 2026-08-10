using System.Numerics;
using Dalamud.Configuration;

namespace SuperFocusGlow;

[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    public bool Enabled { get; set; } = true;
    public bool HideWithGameUi { get; set; } = true;
    public bool DrawInForeground { get; set; } = true;
    public bool ShowGroundRing { get; set; } = true;
    public bool ShowTargetHalo { get; set; } = true;
    public bool ShowRays { get; set; } = true;
    public bool ShowChevron { get; set; } = true;
    public bool ShowFocusLabel { get; set; } = true;
    public bool RainbowMode { get; set; }
    public bool ReducedMotion { get; set; }

    public Vector4 GlowColor { get; set; } = new(1.00f, 0.06f, 0.72f, 1.00f);
    public float Intensity { get; set; } = 1.40f;
    public float SizeScale { get; set; } = 1.20f;
    public float AuraRadius { get; set; } = 62.0f;
    public float PulseSpeed { get; set; } = 0.80f;
    public float PulseAmount { get; set; } = 0.20f;
    public float GroundPadding { get; set; } = 0.75f;
    public float VerticalOffset { get; set; } = 0.15f;

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);

    public void ApplySuperGlowPreset()
    {
        Enabled = true;
        DrawInForeground = true;
        ShowGroundRing = true;
        ShowTargetHalo = true;
        ShowRays = true;
        ShowChevron = true;
        ShowFocusLabel = true;
        RainbowMode = false;
        ReducedMotion = false;
        GlowColor = new Vector4(1.00f, 0.06f, 0.72f, 1.00f);
        Intensity = 1.40f;
        SizeScale = 1.20f;
        AuraRadius = 62.0f;
        PulseSpeed = 0.80f;
        PulseAmount = 0.20f;
        GroundPadding = 0.75f;
        VerticalOffset = 0.15f;
    }

    public void ApplyStaticAccessibilityPreset()
    {
        Enabled = true;
        DrawInForeground = true;
        ShowGroundRing = true;
        ShowTargetHalo = true;
        ShowRays = false;
        ShowChevron = true;
        ShowFocusLabel = true;
        RainbowMode = false;
        ReducedMotion = true;
        GlowColor = new Vector4(0.05f, 0.95f, 1.00f, 1.00f);
        Intensity = 1.30f;
        SizeScale = 1.25f;
        AuraRadius = 66.0f;
        PulseAmount = 0.0f;
        GroundPadding = 0.85f;
        VerticalOffset = 0.15f;
    }

    public void ResetToDefaults()
    {
        var defaults = new Configuration();

        Enabled = defaults.Enabled;
        HideWithGameUi = defaults.HideWithGameUi;
        DrawInForeground = defaults.DrawInForeground;
        ShowGroundRing = defaults.ShowGroundRing;
        ShowTargetHalo = defaults.ShowTargetHalo;
        ShowRays = defaults.ShowRays;
        ShowChevron = defaults.ShowChevron;
        ShowFocusLabel = defaults.ShowFocusLabel;
        RainbowMode = defaults.RainbowMode;
        ReducedMotion = defaults.ReducedMotion;
        GlowColor = defaults.GlowColor;
        Intensity = defaults.Intensity;
        SizeScale = defaults.SizeScale;
        AuraRadius = defaults.AuraRadius;
        PulseSpeed = defaults.PulseSpeed;
        PulseAmount = defaults.PulseAmount;
        GroundPadding = defaults.GroundPadding;
        VerticalOffset = defaults.VerticalOffset;
    }
}
