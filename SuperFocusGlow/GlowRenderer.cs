using System.Diagnostics;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Interface.Utility;

namespace SuperFocusGlow;

internal sealed class GlowRenderer
{
    private const int GroundSegments = 48;
    private const float TwoPi = MathF.PI * 2.0f;

    private readonly Configuration configuration;

    public GlowRenderer(Configuration configuration)
    {
        this.configuration = configuration;
    }

    public void Draw()
    {
        if (!configuration.Enabled ||
            !Plugin.PluginInterface.UiBuilder.ShouldModifyUi ||
            !Plugin.ClientState.IsLoggedIn ||
            Plugin.ClientState.IsPvP ||
            (configuration.HideWithGameUi && Plugin.GameGui.GameUiHidden))
        {
            return;
        }

        // Never retain this wrapper across frames: focus targets can disappear on zone changes,
        // death, respawn, or when the actor leaves the object table.
        IGameObject? focusTarget = Plugin.TargetManager.FocusTarget;
        if (focusTarget is null || !focusTarget.IsValid())
        {
            return;
        }

        var modelHeight = Math.Clamp(1.55f + (focusTarget.HitboxRadius * 0.35f), 1.55f, 8.0f);
        var targetCenterWorld = focusTarget.Position +
                                new Vector3(0.0f, (modelHeight * 0.55f) + configuration.VerticalOffset, 0.0f);

        if (!Plugin.GameGui.WorldToScreen(targetCenterWorld, out var targetCenterScreen))
        {
            return;
        }

        var time = Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
        var reducedMotion = configuration.ReducedMotion ||
                            Plugin.PluginInterface.UiBuilder.ShouldUseReducedMotion;
        var wave = reducedMotion
            ? 0.0f
            : MathF.Sin((float)(time * configuration.PulseSpeed * TwoPi));
        var pulse = reducedMotion ? 1.0f : (wave + 1.0f) * 0.5f;
        var pulseScale = 1.0f + (wave * configuration.PulseAmount);
        var brightness = 0.72f + (pulse * 0.28f);
        var color = GetAnimatedColor(time, reducedMotion);
        var drawList = configuration.DrawInForeground
            ? ImGui.GetForegroundDrawList()
            : ImGui.GetBackgroundDrawList();

        if (configuration.ShowGroundRing)
        {
            DrawGroundRing(drawList, focusTarget, color, brightness, pulseScale);
        }

        var globalScale = Math.Max(0.5f, ImGuiHelpers.GlobalScale);
        var haloRadius = Math.Clamp(
            configuration.AuraRadius * configuration.SizeScale * pulseScale * globalScale,
            18.0f,
            240.0f);

        if (configuration.ShowTargetHalo)
        {
            DrawHalo(drawList, targetCenterScreen, haloRadius, color, brightness, time, reducedMotion, globalScale);
        }

        if (configuration.ShowChevron)
        {
            DrawChevrons(drawList, targetCenterScreen, haloRadius, color, brightness, globalScale);
        }

        if (configuration.ShowFocusLabel)
        {
            DrawFocusLabel(drawList, targetCenterScreen, haloRadius, color, brightness, globalScale);
        }
    }

    private void DrawGroundRing(
        ImDrawListPtr drawList,
        IGameObject target,
        Vector4 color,
        float brightness,
        float pulseScale)
    {
        Span<Vector2> points = stackalloc Vector2[GroundSegments];
        Span<byte> visible = stackalloc byte[GroundSegments];

        var hitbox = Math.Clamp(target.HitboxRadius, 0.45f, 30.0f);
        var radius = Math.Clamp(
            (hitbox + configuration.GroundPadding) * configuration.SizeScale * pulseScale,
            0.60f,
            40.0f);
        var center = target.Position + new Vector3(0.0f, 0.05f, 0.0f);

        for (var index = 0; index < GroundSegments; index++)
        {
            var angle = index * TwoPi / GroundSegments;
            var worldPoint = center + new Vector3(
                MathF.Cos(angle) * radius,
                0.0f,
                MathF.Sin(angle) * radius);

            visible[index] = Plugin.GameGui.WorldToScreen(worldPoint, out points[index])
                ? (byte)1
                : (byte)0;
        }

        var scale = Math.Max(0.5f, ImGuiHelpers.GlobalScale);
        for (var index = 0; index < GroundSegments; index++)
        {
            var next = (index + 1) % GroundSegments;
            if (visible[index] == 0 || visible[next] == 0)
            {
                continue;
            }

            // Avoid a giant cross-screen line if projection/clipping changes between two samples.
            if (Vector2.DistanceSquared(points[index], points[next]) > 250_000.0f)
            {
                continue;
            }

            DrawGlowLine(drawList, points[index], points[next], color, brightness, 2.6f * scale);
        }
    }

    private void DrawHalo(
        ImDrawListPtr drawList,
        Vector2 center,
        float radius,
        Vector4 color,
        float brightness,
        double time,
        bool reducedMotion,
        float globalScale)
    {
        var intensity = Math.Clamp(configuration.Intensity, 0.25f, 3.0f);

        // A very faint inner wash makes the ring read as a glow without hiding mechanics.
        drawList.AddCircleFilled(
            center,
            radius * 0.72f,
            PackColor(color, 0.018f * intensity * brightness),
            64);

        drawList.AddCircle(
            center,
            radius,
            PackColor(color, 0.075f * intensity * brightness),
            64,
            24.0f * intensity * globalScale);
        drawList.AddCircle(
            center,
            radius,
            PackColor(color, 0.18f * intensity * brightness),
            64,
            11.0f * intensity * globalScale);
        drawList.AddCircle(
            center,
            radius,
            PackColor(color, 0.92f * brightness),
            64,
            3.2f * globalScale);
        drawList.AddCircle(
            center,
            radius,
            PackColor(new Vector4(1.0f, 1.0f, 1.0f, color.W), 0.92f * brightness),
            64,
            1.15f * globalScale);

        if (!configuration.ShowRays)
        {
            return;
        }

        var rotation = reducedMotion ? 0.0f : (float)(time * 0.55);
        const int rayCount = 12;
        for (var index = 0; index < rayCount; index++)
        {
            var angle = rotation + (index * TwoPi / rayCount);
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            var inner = center + (direction * (radius + (6.0f * globalScale)));
            var outer = center + (direction * (radius + (18.0f * globalScale)));
            DrawGlowLine(drawList, inner, outer, color, brightness * 0.86f, 2.0f * globalScale);
        }
    }

    private void DrawChevrons(
        ImDrawListPtr drawList,
        Vector2 targetCenter,
        float haloRadius,
        Vector4 color,
        float brightness,
        float globalScale)
    {
        var anchor = targetCenter - new Vector2(0.0f, haloRadius + (26.0f * globalScale));
        var width = 22.0f * configuration.SizeScale * globalScale;
        var height = 15.0f * configuration.SizeScale * globalScale;

        for (var index = 0; index < 2; index++)
        {
            var offset = new Vector2(0.0f, index * -15.0f * globalScale);
            var tip = anchor + offset;
            var left = tip + new Vector2(-width, -height);
            var right = tip + new Vector2(width, -height);

            DrawGlowLine(drawList, left, tip, color, brightness, 3.0f * globalScale);
            DrawGlowLine(drawList, tip, right, color, brightness, 3.0f * globalScale);
        }
    }

    private void DrawFocusLabel(
        ImDrawListPtr drawList,
        Vector2 targetCenter,
        float haloRadius,
        Vector4 color,
        float brightness,
        float globalScale)
    {
        const string label = "FOCUS";
        var textSize = ImGui.CalcTextSize(label);
        var position = targetCenter - new Vector2(
            textSize.X * 0.5f,
            haloRadius + (77.0f * globalScale));

        var glowColor = PackColor(color, 0.32f * configuration.Intensity * brightness);
        var shadowColor = PackColor(new Vector4(0.0f, 0.0f, 0.0f, color.W), 0.96f);
        var coreColor = PackColor(new Vector4(1.0f, 1.0f, 1.0f, color.W), 1.0f);
        var glowOffset = 3.0f * globalScale;

        drawList.AddText(position + new Vector2(-glowOffset, 0.0f), glowColor, label);
        drawList.AddText(position + new Vector2(glowOffset, 0.0f), glowColor, label);
        drawList.AddText(position + new Vector2(0.0f, -glowOffset), glowColor, label);
        drawList.AddText(position + new Vector2(0.0f, glowOffset), glowColor, label);
        drawList.AddText(position + new Vector2(1.0f, 1.0f) * globalScale, shadowColor, label);
        drawList.AddText(position, coreColor, label);
    }

    private void DrawGlowLine(
        ImDrawListPtr drawList,
        Vector2 start,
        Vector2 end,
        Vector4 color,
        float brightness,
        float coreWidth)
    {
        var intensity = Math.Clamp(configuration.Intensity, 0.25f, 3.0f);
        var globalScale = Math.Max(0.5f, ImGuiHelpers.GlobalScale);

        drawList.AddLine(
            start,
            end,
            PackColor(color, 0.075f * intensity * brightness),
            coreWidth + (19.0f * intensity * globalScale));
        drawList.AddLine(
            start,
            end,
            PackColor(color, 0.20f * intensity * brightness),
            coreWidth + (8.0f * intensity * globalScale));
        drawList.AddLine(
            start,
            end,
            PackColor(color, 0.94f * brightness),
            coreWidth);
        drawList.AddLine(
            start,
            end,
            PackColor(new Vector4(1.0f, 1.0f, 1.0f, color.W), 0.95f * brightness),
            Math.Max(1.0f, coreWidth * 0.38f));
    }

    private Vector4 GetAnimatedColor(double time, bool reducedMotion)
    {
        if (!configuration.RainbowMode)
        {
            return configuration.GlowColor;
        }

        // Rainbow cycling is motion too. Freeze it when either Dalamud or the
        // plugin's own accessibility option asks for reduced movement.
        var hue = reducedMotion ? 0.52f : (float)((time * 0.09) % 1.0);
        return HsvToRgb(hue, 0.88f, 1.0f, configuration.GlowColor.W);
    }

    private static Vector4 HsvToRgb(float hue, float saturation, float value, float alpha)
    {
        var scaled = hue * 6.0f;
        var sector = (int)MathF.Floor(scaled);
        var fraction = scaled - sector;
        var p = value * (1.0f - saturation);
        var q = value * (1.0f - (fraction * saturation));
        var t = value * (1.0f - ((1.0f - fraction) * saturation));

        return (sector % 6) switch
        {
            0 => new Vector4(value, t, p, alpha),
            1 => new Vector4(q, value, p, alpha),
            2 => new Vector4(p, value, t, alpha),
            3 => new Vector4(p, q, value, alpha),
            4 => new Vector4(t, p, value, alpha),
            _ => new Vector4(value, p, q, alpha),
        };
    }

    private static uint PackColor(Vector4 color, float alpha)
    {
        var red = (uint)(Math.Clamp(color.X, 0.0f, 1.0f) * 255.0f + 0.5f);
        var green = (uint)(Math.Clamp(color.Y, 0.0f, 1.0f) * 255.0f + 0.5f);
        var blue = (uint)(Math.Clamp(color.Z, 0.0f, 1.0f) * 255.0f + 0.5f);
        var packedAlpha = (uint)(Math.Clamp(alpha * color.W, 0.0f, 1.0f) * 255.0f + 0.5f);

        return red | (green << 8) | (blue << 16) | (packedAlpha << 24);
    }
}
