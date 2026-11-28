using WixToolset.BootstrapperApplicationApi;

namespace SakuBA;

/// <summary>
/// Стадии "чистой переустановки": сначала полное удаление, затем установка с нуля.
/// </summary>
public enum ReinstallStage
{
    /// <summary>Переустановка не выполняется.</summary>
    None,
    /// <summary>Выполняется удаление (Uninstall) — первая половина переустановки.</summary>
    Uninstalling,
    /// <summary>Удаление завершено, ждём повторного Detect, чтобы движок обновил состояние пакетов.</summary>
    Redetecting,
    /// <summary>Выполняется установка (Install) — вторая половина переустановки.</summary>
    Installing,
}

public class Model
{
    private const string BurnInstallDirectoryVariable = "InstallFolder";
    private const string BurnVersionVariable = "WixBundleVersion";

    public Model(SakuBA_App bootstrapper)
    {
        BootstrapManifest = bootstrapper.BootstrapManifest;
        Bootstrapper = bootstrapper;
        Command = bootstrapper.Command;
        Engine = bootstrapper.Engine;
        Version = Engine?.GetVariableVersion(BurnVersionVariable) ?? "";
    }

    public IBootstrapperApplicationData? BootstrapManifest { get; }
    public IDefaultBootstrapperApplication Bootstrapper { get; }
    public IBootstrapperCommand? Command { get; }
    public IEngine? Engine { get; }
    public int Result { get; set; }
    public string Version { get; private set; }
    public LaunchAction PlannedAction { get; set; }

    /// <summary>Текущая стадия чистой переустановки (Uninstall -> Detect -> Install).</summary>
    public ReinstallStage ReinstallStage { get; set; }

    public string InstallDirectory
    {
        get
        {
            if (Engine?.ContainsVariable(BurnInstallDirectoryVariable) == false)
                return string.Empty;
            return Engine?.GetVariableString(BurnInstallDirectoryVariable) ?? string.Empty;
        }
        set => Engine?.SetVariableString(BurnInstallDirectoryVariable, value, false);
    }

    public string GetPackageName(string packageId)
    {
        return BootstrapManifest?.Bundle.Packages.TryGetValue(packageId, out var package) == true ? package.DisplayName : packageId;
    }
}