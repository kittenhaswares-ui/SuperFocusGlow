using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace SuperFocusGlow;

internal sealed class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    public ConfigWindow(Configuration configuration)
        : base("Super Focus Glow###SuperFocusGlowConfig")
    {
        this.configuration = configuration;

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(470.0f, 560.0f),
            MaximumSize = new Vector2(760.0f, 900.0f),
        };
    }

    public void Dispose()
    {
    }

    public override void Draw()
    {
        var changed = false;

        ImGui.TextWrapped(
            "The normal focus-target marker stays visible. This plugin adds an extra-bright " +
            "neon aura, ground ring, and large chevrons.");
        ImGui.Spacing();

        if (Plugin.ClientState.IsPvP)
        {
            ImGui.TextColored(
                new Vector4(0.30f, 0.85f, 1.0f, 1.0f),
                "PvP detected — Super Focus Glow remains active.");
        }

        var focus = Plugin.TargetManager.FocusTarget;
        var hasValidFocus = focus is not null && focus.IsValid();
        ImGui.TextColored(
            hasValidFocus
                ? new Vector4(0.30f, 1.0f, 0.55f, 1.0f)
                : new Vector4(1.0f, 0.78f, 0.25f, 1.0f),
            hasValidFocus
                ? "Focus target detected — the disco ball is armed."
                : "No valid focus target is currently set.");

        DrawSectionHeader("Quick presets");

        if (ImGui.Button("SUPER GLOWY"))
        {
            configuration.ApplySuperGlowPreset();
            configuration.Save();
        }

        ImGui.SameLine();
        if (ImGui.Button("Static / reduced motion"))
        {
            configuration.ApplyStaticAccessibilityPreset();
            configuration.Save();
        }

        ImGui.SameLine();
        if (ImGui.Button("Reset"))
        {
            configuration.ResetToDefaults();
            configuration.Save();
        }

        DrawSectionHeader("General");

        var enabled = configuration.Enabled;
        if (ImGui.Checkbox("Glow enabled", ref enabled))
        {
            configuration.Enabled = enabled;
            changed = true;
        }

        var hideWithUi = configuration.HideWithGameUi;
        if (ImGui.Checkbox("Hide with game UI", ref hideWithUi))
        {
            configuration.HideWithGameUi = hideWithUi;
            changed = true;
        }

        var foreground = configuration.DrawInForeground;
        if (ImGui.Checkbox("Draw in foreground", ref foreground))
        {
            configuration.DrawInForeground = foreground;
            changed = true;
        }

        var reducedMotion = configuration.ReducedMotion;
        if (ImGui.Checkbox("Reduce animations", ref reducedMotion))
        {
            configuration.ReducedMotion = reducedMotion;
            changed = true;
        }

        var rainbow = configuration.RainbowMode;
        if (ImGui.Checkbox("Rainbow mode", ref rainbow))
        {
            configuration.RainbowMode = rainbow;
            changed = true;
        }

        DrawSectionHeader("Elements");

        var groundRing = configuration.ShowGroundRing;
        if (ImGui.Checkbox("Glowing ground ring", ref groundRing))
        {
            configuration.ShowGroundRing = groundRing;
            changed = true;
        }

        var halo = configuration.ShowTargetHalo;
        if (ImGui.Checkbox("Halo around target", ref halo))
        {
            configuration.ShowTargetHalo = halo;
            changed = true;
        }

        var rays = configuration.ShowRays;
        if (ImGui.Checkbox("Rotating rays", ref rays))
        {
            configuration.ShowRays = rays;
            changed = true;
        }

        var chevron = configuration.ShowChevron;
        if (ImGui.Checkbox("Large chevrons", ref chevron))
        {
            configuration.ShowChevron = chevron;
            changed = true;
        }

        var label = configuration.ShowFocusLabel;
        if (ImGui.Checkbox("FOCUS label", ref label))
        {
            configuration.ShowFocusLabel = label;
            changed = true;
        }

        DrawSectionHeader("Appearance");

        var glowColor = configuration.GlowColor;
        if (ImGui.ColorEdit4("Glow color", ref glowColor))
        {
            configuration.GlowColor = glowColor;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var intensity = configuration.Intensity;
        if (ImGui.SliderFloat("Intensity", ref intensity, 0.25f, 2.50f, "%.2f"))
        {
            configuration.Intensity = intensity;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var sizeScale = configuration.SizeScale;
        if (ImGui.SliderFloat("Overall size", ref sizeScale, 0.60f, 2.00f, "%.2f"))
        {
            configuration.SizeScale = sizeScale;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var auraRadius = configuration.AuraRadius;
        if (ImGui.SliderFloat("Halo radius", ref auraRadius, 24.0f, 120.0f, "%.0f px"))
        {
            configuration.AuraRadius = auraRadius;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var pulseSpeed = configuration.PulseSpeed;
        if (ImGui.SliderFloat("Pulse speed", ref pulseSpeed, 0.10f, 2.00f, "%.2f Hz"))
        {
            configuration.PulseSpeed = pulseSpeed;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var pulseAmount = configuration.PulseAmount;
        if (ImGui.SliderFloat("Pulse strength", ref pulseAmount, 0.0f, 0.45f, "%.2f"))
        {
            configuration.PulseAmount = pulseAmount;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var groundPadding = configuration.GroundPadding;
        if (ImGui.SliderFloat("Hitbox edge padding", ref groundPadding, 0.0f, 4.0f, "%.2f yalm"))
        {
            configuration.GroundPadding = groundPadding;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var verticalOffset = configuration.VerticalOffset;
        if (ImGui.SliderFloat("Vertical offset", ref verticalOffset, -1.0f, 5.0f, "%.2f yalm"))
        {
            configuration.VerticalOffset = verticalOffset;
            changed = true;
        }

        ImGui.Spacing();
        ImGui.TextDisabled("Slash command: /focusglow");

        if (changed)
        {
            configuration.Save();
        }
    }

    private static void DrawSectionHeader(string label)
    {
        ImGui.Spacing();
        ImGui.TextUnformatted(label);
        ImGui.Separator();
    }
}
