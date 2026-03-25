public static class CoinsManager
{
    public static void AddCoins(int coinsToAdd)
    {
        SaveAndLoadData.saveData.inGameCurrency += coinsToAdd;
    }

    public static void RemoveCoins(int coinsToRemove)
    {
        SaveAndLoadData.saveData.inGameCurrency -= coinsToRemove;
    }
}
