public static class SpellData
{
    public static bool HasLightCommand = false;
    public static bool HasSpawnCommand = false;
    public static bool HasInvisCommand = false;

    // Call this if you ever need to manually reset during a playthrough
    public static void ResetAllSpells()
    {
        HasLightCommand = false;
        HasSpawnCommand = false;
        HasInvisCommand = false;
    }
}