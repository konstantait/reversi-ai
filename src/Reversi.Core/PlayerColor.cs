namespace Reversi.Core
{
    /// <summary>
    /// Colour of a disc or a player; the codes match the cell and side codes of GameSnapshot.
    /// </summary>
    public enum PlayerColor
    {
        /// <summary>Black: code 1, moves first.</summary>
        Black = 1,

        /// <summary>White: code -1.</summary>
        White = -1
    }
}
