using System.Reflection;

namespace NurseryPOS.Helpers;

public static class AppVersion
{
    public const string AppTitle = "Green Leaf Nursery POS";

    public static string Number =>
        Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            ?.Split('+')[0]
        ?? "1.0.0";

    public static string WindowTitle => $"{AppTitle} v{Number}";
}
