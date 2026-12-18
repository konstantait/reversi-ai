using System;
using Reversi.AI;
using Reversi.Algebra;

namespace Reversi.Controllers
{
    /// <summary>
    /// Single point of access to the active model and the configuration of the experiment (Singleton).
    /// Weights are loaded once and kept as a copy; readers get copies. All members are thread-safe.
    /// </summary>
    public sealed class ModelRegistry
    {
        /// <summary>
        /// Config line of the untrained model with zero weights.
        /// </summary>
        public const string UntrainedConfig = "none";

        private readonly object sync = new object();
        private ExperimentConfig config;
        private string modelConfig;
        private ISparseVector weights;

        private ModelRegistry()
        {
            Reset();
        }

        /// <summary>
        /// Gets the only instance.
        /// </summary>
        public static ModelRegistry Instance { get; } = new ModelRegistry();

        /// <summary>
        /// Gets the configuration of the experiment; ExperimentConfig.Default after Reset.
        /// </summary>
        public ExperimentConfig Config
        {
            get
            {
                lock (sync)
                {
                    return config;
                }
            }
        }

        /// <summary>
        /// Gets the config line of the active model; UntrainedConfig after Reset.
        /// </summary>
        public string ModelConfig
        {
            get
            {
                lock (sync)
                {
                    return modelConfig;
                }
            }
        }

        /// <summary>
        /// Returns a copy of the active weights; the file is not read.
        /// </summary>
        public ISparseVector GetWeights()
        {
            lock (sync)
            {
                return Copy(weights);
            }
        }

        /// <summary>
        /// Returns an evaluator on a copy of the active weights; the file is not read.
        /// </summary>
        public LinearEvaluator CreateEvaluator()
        {
            lock (sync)
            {
                return new LinearEvaluator(weights);
            }
        }

        /// <summary>
        /// Sets the configuration of the experiment.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="config"/> is null.</exception>
        public void SetConfig(ExperimentConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            lock (sync)
            {
                this.config = config;
            }
        }

        /// <summary>
        /// Makes a copy of the weights and the config line the active model.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="weights"/> or <paramref name="modelConfig"/> is null.</exception>
        /// <exception cref="ArgumentException">The dimension is not 389, or the config line is empty or contains CR or LF.</exception>
        public void SetModel(ISparseVector weights, string modelConfig)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (weights.Dimension != FeatureExtractor.Dimension)
            {
                throw new ArgumentException("The dimension of the weights must be 389.", nameof(weights));
            }

            if (modelConfig == null)
            {
                throw new ArgumentNullException(nameof(modelConfig));
            }

            if (modelConfig.Length == 0 || modelConfig.IndexOf('\r') >= 0 || modelConfig.IndexOf('\n') >= 0)
            {
                throw new ArgumentException("The config must be one non-empty line.", nameof(modelConfig));
            }

            ISparseVector copy = Copy(weights);
            lock (sync)
            {
                this.weights = copy;
                this.modelConfig = modelConfig;
            }
        }

        /// <summary>
        /// Reads the weights file with WeightsStorage.Load; on success its weights and config line become active.
        /// Every exception passes through, and the active model is not changed.
        /// </summary>
        /// <exception cref="System.IO.InvalidDataException">The file is not a valid weights file.</exception>
        public void Load(string path)
        {
            string fileConfig;
            ISparseVector loaded = WeightsStorage.Load(path, out fileConfig);
            lock (sync)
            {
                weights = loaded;
                modelConfig = fileConfig;
            }
        }

        /// <summary>
        /// Writes the active weights and ModelConfig with WeightsStorage.Save; exceptions pass through.
        /// </summary>
        public void Save(string path)
        {
            ISparseVector active;
            string activeConfig;
            lock (sync)
            {
                active = Copy(weights);
                activeConfig = modelConfig;
            }

            WeightsStorage.Save(path, active, activeConfig);
        }

        /// <summary>
        /// Restores the initial state: zero weights of dimension 389, UntrainedConfig and ExperimentConfig.Default.
        /// </summary>
        public void Reset()
        {
            lock (sync)
            {
                weights = new SparseVector(FeatureExtractor.Dimension);
                modelConfig = UntrainedConfig;
                config = ExperimentConfig.Default;
            }
        }

        // Returns a new sparse vector with the same dimension and non-zero coordinates.
        private static ISparseVector Copy(ISparseVector source)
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
