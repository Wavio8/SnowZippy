public static class FrostlineStory
{
    public const string WinterMap = "Day";
    public const int FirstDistance = 50;
    public const int SecondDistance = 100;
    public const int CoinsInOneRun = 15;

    public static int Stars(int distance, int coins)
    {
        return (distance >= FirstDistance ? 1 : 0)
            + (distance >= SecondDistance ? 1 : 0)
            + (coins >= CoinsInOneRun ? 1 : 0);
    }

    public static string Accessory(string key) => key switch
    {
        "Smart" => "Наряд",
        "Safety" => "Каска",
        "Party Hat" => "Колпак",
        _ => key
    };
}
