namespace Shooter
{
    /// <summary>
    /// Lightweight static holder that survives scene loads within a play session.
    /// Stores which weapon the player picked in the main menu so the
    /// shooting range scene can spawn it.
    /// </summary>
    public static class GameState
    {
        public static int SelectedWeaponIndex = 0;
    }
}
