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
            "Der normale Fokus-Pfeil bleibt erhalten. Dieses Plugin legt eine extra auffällige " +
            "Neon-Aura, einen Bodenring und große Chevrons darüber.");
        ImGui.Spacing();

        if (Plugin.ClientState.IsPvP)
        {
            ImGui.TextColored(
                new Vector4(1.0f, 0.35f, 0.30f, 1.0f),
                "PvP erkannt: Glow ist gemäß Dalamud-Richtlinien deaktiviert.");
        }
        else
        {
            var focus = Plugin.TargetManager.FocusTarget;
            var hasValidFocus = focus is not null && focus.IsValid();
            ImGui.TextColored(
                hasValidFocus
                    ? new Vector4(0.30f, 1.0f, 0.55f, 1.0f)
                    : new Vector4(1.0f, 0.78f, 0.25f, 1.0f),
                hasValidFocus
                    ? "Fokusziel erkannt — die Diskokugel ist bewaffnet."
                    : "Gerade ist kein gültiges Fokusziel gesetzt.");
        }

        DrawSectionHeader("Schnellwahl");

        if (ImGui.Button("SUPER GLOWY"))
        {
            configuration.ApplySuperGlowPreset();
            configuration.Save();
        }

        ImGui.SameLine();
        if (ImGui.Button("Statisch / reizarm"))
        {
            configuration.ApplyStaticAccessibilityPreset();
            configuration.Save();
        }

        ImGui.SameLine();
        if (ImGui.Button("Zurücksetzen"))
        {
            configuration.ResetToDefaults();
            configuration.Save();
        }

        DrawSectionHeader("Allgemein");

        var enabled = configuration.Enabled;
        if (ImGui.Checkbox("Glow aktiviert", ref enabled))
        {
            configuration.Enabled = enabled;
            changed = true;
        }

        var hideWithUi = configuration.HideWithGameUi;
        if (ImGui.Checkbox("Mit dem Spiel-UI ausblenden", ref hideWithUi))
        {
            configuration.HideWithGameUi = hideWithUi;
            changed = true;
        }

        var foreground = configuration.DrawInForeground;
        if (ImGui.Checkbox("Im Vordergrund zeichnen", ref foreground))
        {
            configuration.DrawInForeground = foreground;
            changed = true;
        }

        var reducedMotion = configuration.ReducedMotion;
        if (ImGui.Checkbox("Animationen reduzieren", ref reducedMotion))
        {
            configuration.ReducedMotion = reducedMotion;
            changed = true;
        }

        var rainbow = configuration.RainbowMode;
        if (ImGui.Checkbox("Regenbogenmodus", ref rainbow))
        {
            configuration.RainbowMode = rainbow;
            changed = true;
        }

        DrawSectionHeader("Elemente");

        var groundRing = configuration.ShowGroundRing;
        if (ImGui.Checkbox("Leuchtender Bodenring", ref groundRing))
        {
            configuration.ShowGroundRing = groundRing;
            changed = true;
        }

        var halo = configuration.ShowTargetHalo;
        if (ImGui.Checkbox("Halo um das Ziel", ref halo))
        {
            configuration.ShowTargetHalo = halo;
            changed = true;
        }

        var rays = configuration.ShowRays;
        if (ImGui.Checkbox("Rotierende Strahlen", ref rays))
        {
            configuration.ShowRays = rays;
            changed = true;
        }

        var chevron = configuration.ShowChevron;
        if (ImGui.Checkbox("Große Chevrons", ref chevron))
        {
            configuration.ShowChevron = chevron;
            changed = true;
        }

        var label = configuration.ShowFocusLabel;
        if (ImGui.Checkbox("FOCUS-Schriftzug", ref label))
        {
            configuration.ShowFocusLabel = label;
            changed = true;
        }

        DrawSectionHeader("Look");

        var glowColor = configuration.GlowColor;
        if (ImGui.ColorEdit4("Glow-Farbe", ref glowColor))
        {
            configuration.GlowColor = glowColor;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var intensity = configuration.Intensity;
        if (ImGui.SliderFloat("Intensität", ref intensity, 0.25f, 2.50f, "%.2f"))
        {
            configuration.Intensity = intensity;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var sizeScale = configuration.SizeScale;
        if (ImGui.SliderFloat("Gesamtgröße", ref sizeScale, 0.60f, 2.00f, "%.2f"))
        {
            configuration.SizeScale = sizeScale;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var auraRadius = configuration.AuraRadius;
        if (ImGui.SliderFloat("Halo-Radius", ref auraRadius, 24.0f, 120.0f, "%.0f px"))
        {
            configuration.AuraRadius = auraRadius;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var pulseSpeed = configuration.PulseSpeed;
        if (ImGui.SliderFloat("Pulsgeschwindigkeit", ref pulseSpeed, 0.10f, 2.00f, "%.2f Hz"))
        {
            configuration.PulseSpeed = pulseSpeed;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var pulseAmount = configuration.PulseAmount;
        if (ImGui.SliderFloat("Pulsstärke", ref pulseAmount, 0.0f, 0.45f, "%.2f"))
        {
            configuration.PulseAmount = pulseAmount;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var groundPadding = configuration.GroundPadding;
        if (ImGui.SliderFloat("Abstand zum Hitbox-Rand", ref groundPadding, 0.0f, 4.0f, "%.2f yalm"))
        {
            configuration.GroundPadding = groundPadding;
            changed = true;
        }

        ImGui.SetNextItemWidth(300.0f);
        var verticalOffset = configuration.VerticalOffset;
        if (ImGui.SliderFloat("Vertikale Korrektur", ref verticalOffset, -1.0f, 5.0f, "%.2f yalm"))
        {
            configuration.VerticalOffset = verticalOffset;
            changed = true;
        }

        ImGui.Spacing();
        ImGui.TextDisabled("Slash-Befehl: /focusglow");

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
