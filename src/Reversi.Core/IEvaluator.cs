namespace Reversi.Core
{
    /// <summary>
    /// Strategy contract of a position evaluation function.
    /// </summary>
    public interface IEvaluator
    {
        /// <summary>
        /// Evaluates the position from the point of view of black;
        /// a non-terminal position gets a value in the open interval (-1; 1).
        /// </summary>
        /// <param name="board">Position to evaluate.</param>
        /// <param name="sideToMove">Side to move in the position.</param>
        double Evaluate(Board board, PlayerColor sideToMove);
    }
}
