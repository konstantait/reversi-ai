using System;
using System.Threading;

namespace Reversi.Core
{
    /// <summary>
    /// Strategy contract of a player: the colour, the name and the choice of a move.
    /// </summary>
    public abstract class Player
    {
        /// <summary>
        /// Initializes the colour and the name of the player.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is null.</exception>
        /// <exception cref="ArgumentException">The name is empty or consists of white space, or the colour is neither Black nor White.</exception>
        protected Player(PlayerColor color, string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (name.Trim().Length == 0)
            {
                throw new ArgumentException("The name must not be empty.", nameof(name));
            }

            Rules.CheckColor(color, nameof(color));
            Color = color;
            Name = name;
        }

        /// <summary>
        /// Gets the colour of the player.
        /// </summary>
        public PlayerColor Color { get; }

        /// <summary>
        /// Gets the name of the player.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Chooses a move for the position; called only when the colour of the player has a valid move.
        /// </summary>
        /// <param name="board">Current position.</param>
        /// <param name="cancellationToken">Token that cancels the choice.</param>
        public abstract Move ChooseMove(Board board, CancellationToken cancellationToken);

        /// <summary>
        /// Returns the name of the player.
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
