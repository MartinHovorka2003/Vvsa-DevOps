namespace MyBlazorApp.BusinessLogic;

/// <summary>
/// Prevody teplôt zobrazené na stránke Weather.
/// </summary>
public static class TemperatureConverter
{
    /// <summary>Stupne Celzia na stupne Fahrenheita (zaokrúhlené nadol ako v pôvodnej stránke).</summary>
    public static int ToFahrenheit(int celsius) => 32 + (int)(celsius / 0.5556);

    /// <summary>Stupne Celzia na Kelviny.</summary>
    public static decimal ToKelvin(int celsius) => celsius + 273.15m;
}
