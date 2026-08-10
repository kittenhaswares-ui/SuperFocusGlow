using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace SuperFocusGlow;

public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/focusglow";

    [PluginService]
    internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;

    [PluginService]
    internal static ICommandManager CommandManager { get; private set; } = null!;

    [PluginService]
    internal static ITargetManager TargetManager { get; private set; } = null!;

    [PluginService]
    internal static IGameGui GameGui { get; private set; } = null!;

    [PluginService]
    internal static IClientState ClientState { get; private set; } = null!;

    internal Configuration Configuration { get; }

    private readonly WindowSystem windowSystem = new("SuperFocusGlow");
    private readonly ConfigWindow configWindow;
    private readonly GlowRenderer glowRenderer;

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        configWindow = new ConfigWindow(Configuration);
        glowRenderer = new GlowRenderer(Configuration);

        windowSystem.AddWindow(configWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Öffnet die Einstellungen. Optionen: on, off, toggle, super, static, reset",
        });

        PluginInterface.UiBuilder.Draw += Draw;
        PluginInterface.UiBuilder.OpenConfigUi += OpenConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += OpenConfigUi;
    }

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= OpenConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= OpenConfigUi;
        CommandManager.RemoveHandler(CommandName);
        windowSystem.RemoveAllWindows();
        configWindow.Dispose();
    }

    private void Draw()
    {
        glowRenderer.Draw();
        windowSystem.Draw();
    }

    private void OpenConfigUi() => configWindow.IsOpen = true;

    private void OnCommand(string command, string arguments)
    {
        switch (arguments.Trim().ToLowerInvariant())
        {
            case "on":
                Configuration.Enabled = true;
                Configuration.Save();
                break;

            case "off":
                Configuration.Enabled = false;
                Configuration.Save();
                break;

            case "toggle":
                Configuration.Enabled = !Configuration.Enabled;
                Configuration.Save();
                break;

            case "super":
            case "nuclear":
                Configuration.ApplySuperGlowPreset();
                Configuration.Save();
                break;

            case "static":
            case "ruhig":
                Configuration.ApplyStaticAccessibilityPreset();
                Configuration.Save();
                break;

            case "reset":
                Configuration.ResetToDefaults();
                Configuration.Save();
                break;

            case "":
            case "config":
            default:
                configWindow.Toggle();
                break;
        }
    }
}
