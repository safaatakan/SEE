namespace SEE.Game.GameModes
{
    /// <summary>
    /// The size of the player within the code city.
    /// Used to decide which game modes are offered.
    /// </summary>
    public enum PlayerScale
    {
        /// <summary>
        /// The player walks inside the city (e.g., after pressing J).
        /// </summary>
        Small,

        /// <summary>
        /// The player looks at the city from above (normal SEE view).
        /// </summary>
        Big
    }
}
