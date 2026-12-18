using Reversi.Core;

namespace Reversi.Controllers
{
    public interface IBoardView
    {
        void ShowPosition(Board board, PlayerColor sideToMove, int moveNumber, int positionCount,
            double evaluation, bool canStepBack, bool canStepForward);
    }
}
