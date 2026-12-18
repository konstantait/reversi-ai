using System;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Learned evaluation V(s; w) = tanh(w . phi(s)) with the features of <see cref="FeatureExtractor"/>.
    /// </summary>
    public sealed class LinearEvaluator : IEvaluator
    {
        private readonly ISparseVector weights;

        /// <summary>
        /// Creates an evaluator with a copy of the weights; later changes of the source do not affect it.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="weights"/> is null.</exception>
        /// <exception cref="ArgumentException">The dimension is not 389.</exception>
        public LinearEvaluator(ISparseVector weights)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (weights.Dimension != FeatureExtractor.Dimension)
            {
                throw new ArgumentException("The dimension of the weights must be 389.", nameof(weights));
            }

            this.weights = Copy(weights);
        }

        /// <summary>
        /// Gets a new copy of the weights on every call.
        /// </summary>
        public ISparseVector Weights
        {
            get { return Copy(weights); }
        }

        /// <summary>
        /// Returns tanh(w . phi(board, sideToMove)) from the point of view of black.
        /// An OverflowException of the dot product is not caught.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The side to move is neither Black nor White.</exception>
        /// <exception cref="OverflowException">The dot product is not finite.</exception>
        public double Evaluate(Board board, PlayerColor sideToMove)
        {
            return Math.Tanh(weights.Dot(FeatureExtractor.Extract(board, sideToMove)));
        }

        // Returns a new sparse vector with the same dimension and non-zero coordinates.
        internal static ISparseVector Copy(ISparseVector source)
        {
            var copy = new SparseVector(source.Dimension);
            foreach (SparseEntry entry in source.NonZeroEntries())
            {
                copy.Set(entry.Index, entry.Value);
            }

            return copy;
        }
    }
}
