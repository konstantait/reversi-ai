using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Controllers;
using Reversi.Core;

namespace Reversi.Tests.Controllers
{
    [TestClass]
    public class ModelRegistryUnitTest
    {
        private const string Header = "REVERSI-WEIGHTS v1\nschema 1\ndim 389\nconfig games=1\n";

        [TestInitialize]
        public void Initialize()
        {
            ModelRegistry.Instance.Reset();
        }

        // G01: Instance is one object.
        [TestMethod]
        public void Instance_TwoReads_ReturnsSameObject()
        {
            // Arrange
            ModelRegistry first = ModelRegistry.Instance;

            // Act
            ModelRegistry second = ModelRegistry.Instance;

            // Assert
            Assert.IsNotNull(first);
            Assert.AreSame(first, second);
        }

        // G01: After Reset the registry has 389 zero weights, UntrainedConfig "none" and the values of ExperimentConfig.Default.
        [TestMethod]
        public void Reset_AfterChanges_RestoresInitialState()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetConfig(new ExperimentConfig(5, 0.2, 0.1, 0.3, 0.2, 2, 3, 50.0, 9));
            registry.SetModel(CreateWeights(), "games=5");

            // Act
            registry.Reset();

            // Assert
            ISparseVector weights = registry.GetWeights();
            Assert.AreEqual(389, weights.Dimension);
            Assert.AreEqual(0, weights.NonZeroCount);
            Assert.AreEqual("none", ModelRegistry.UntrainedConfig);
            Assert.AreEqual(ModelRegistry.UntrainedConfig, registry.ModelConfig);
            AssertDefaultConfig(registry.Config);
        }

        // G02: GetWeights returns a copy: changing it does not change the registry.
        [TestMethod]
        public void GetWeights_ChangedCopy_DoesNotAffectRegistry()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetModel(CreateWeights(), "games=5");
            ISparseVector copy = registry.GetWeights();

            // Act
            copy.Set(0, 99.0);

            // Assert
            Assert.AreNotSame(copy, registry.GetWeights());
            Assert.AreEqual(CreateWeights(), registry.GetWeights());
        }

        // G02: CreateEvaluator works on a copy: a later SetModel does not change an evaluator created before it.
        [TestMethod]
        public void CreateEvaluator_SetModelAfterwards_KeepsOldWeights()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetModel(CreateWeights(), "games=5");
            LinearEvaluator evaluator = registry.CreateEvaluator();

            // Act
            registry.SetModel(new SparseVector(389), "games=6");

            // Assert
            Assert.AreEqual(CreateWeights(), evaluator.Weights);
            Assert.AreEqual(new LinearEvaluator(CreateWeights()).Evaluate(Board.CreateInitial(), PlayerColor.Black),
                evaluator.Evaluate(Board.CreateInitial(), PlayerColor.Black));
        }

        // G02: SetModel keeps a copy: changing the source vector afterwards does not change the registry.
        [TestMethod]
        public void SetModel_ChangedSource_KeepsCopy()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            ISparseVector source = CreateWeights();
            registry.SetModel(source, "games=5");

            // Act
            source.Set(0, 99.0);

            // Assert
            Assert.AreEqual(CreateWeights(), registry.GetWeights());
            Assert.AreEqual("games=5", registry.ModelConfig);
        }

        // G02: SetModel rejects null weights with ArgumentNullException; the model is unchanged.
        [TestMethod]
        public void SetModel_NullWeights_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            AssertSetModelRejected<ArgumentNullException>(null, "games=5");
        }

        // G02: SetModel rejects weights of dimension 388 with ArgumentException; the model is unchanged.
        [TestMethod]
        public void SetModel_Dimension388_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            AssertSetModelRejected<ArgumentException>(new SparseVector(388), "games=5");
        }

        // G02: SetModel rejects a null config with ArgumentNullException; the model is unchanged.
        [TestMethod]
        public void SetModel_NullModelConfig_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            AssertSetModelRejected<ArgumentNullException>(CreateWeights(), null);
        }

        // G02: SetModel rejects an empty config with ArgumentException; the model is unchanged.
        [TestMethod]
        public void SetModel_EmptyModelConfig_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            AssertSetModelRejected<ArgumentException>(CreateWeights(), string.Empty);
        }

        // G02: SetModel rejects a config with CR with ArgumentException; the model is unchanged.
        [TestMethod]
        public void SetModel_ModelConfigWithCarriageReturn_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            AssertSetModelRejected<ArgumentException>(CreateWeights(), "games=5\rseed=1");
        }

        // G02: SetModel rejects a config with LF with ArgumentException; the model is unchanged.
        [TestMethod]
        public void SetModel_ModelConfigWithLineFeed_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            AssertSetModelRejected<ArgumentException>(CreateWeights(), "games=5\nseed=1");
        }

        // G02: SetConfig rejects null with ArgumentNullException; the config is unchanged.
        [TestMethod]
        public void SetConfig_Null_ThrowsArgumentNullException()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;

            // Act
            Assert.ThrowsException<ArgumentNullException>(() => registry.SetConfig(null));

            // Assert
            AssertDefaultConfig(registry.Config);
        }

        // G02: SetConfig replaces the configuration of the experiment.
        [TestMethod]
        public void SetConfig_Config_ReplacesConfig()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            var config = new ExperimentConfig(5, 0.2, 0.1, 0.3, 0.2, 2, 3, 50.0, 9);

            // Act
            registry.SetConfig(config);

            // Assert
            Assert.AreEqual(config.ToString(), registry.Config.ToString());
            Assert.AreEqual(50.0, registry.Config.HeuristicScale);
        }

        // G03: Save writes the same text as WeightsStorage.Write of the active weights and ModelConfig.
        [TestMethod]
        public void Save_ActiveModel_WritesWeightsStorageText()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetModel(CreateWeights(), "games=5 seed=3");
            var expected = new StringWriter();
            WeightsStorage.Write(expected, CreateWeights(), "games=5 seed=3");
            string path = TempPath();
            try
            {
                // Act
                registry.Save(path);

                // Assert
                Assert.AreEqual(expected.ToString(), File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        // G03: Load of a valid file makes its weights and its config line active.
        [TestMethod]
        public void Load_ValidFile_SetsWeightsAndModelConfig()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            string path = TempPath();
            WeightsStorage.Save(path, CreateWeights(), "games=7 seed=2");
            try
            {
                // Act
                registry.Load(path);

                // Assert
                Assert.AreEqual(CreateWeights(), registry.GetWeights());
                Assert.AreEqual("games=7 seed=2", registry.ModelConfig);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // G04: A file with "dim 388" is rejected with InvalidDataException; the active model stays.
        [TestMethod]
        public void Load_Dimension388_ThrowsAndKeepsModel()
        {
            // Arrange

            // Act & Assert
            AssertLoadRejected("REVERSI-WEIGHTS v1\nschema 1\ndim 388\nconfig games=1\n0 1.5\n");
        }

        // G04: A file with index 389 is rejected with InvalidDataException; the active model stays.
        [TestMethod]
        public void Load_Index389_ThrowsAndKeepsModel()
        {
            // Arrange

            // Act & Assert
            AssertLoadRejected(Header + "0 1.5\n389 2.5\n");
        }

        // G04: A file with a repeated index is rejected with InvalidDataException; the active model stays.
        [TestMethod]
        public void Load_RepeatedIndex_ThrowsAndKeepsModel()
        {
            // Arrange

            // Act & Assert
            AssertLoadRejected(Header + "5 1.5\n5 2.5\n");
        }

        // G04: A file with NaN is rejected with InvalidDataException; the active model stays.
        [TestMethod]
        public void Load_NaN_ThrowsAndKeepsModel()
        {
            // Arrange

            // Act & Assert
            AssertLoadRejected(Header + "5 1.5\n6 NaN\n");
        }

        // G04: A missing file is rejected with FileNotFoundException; the active model stays.
        [TestMethod]
        public void Load_MissingFile_ThrowsFileNotFoundException()
        {
            // Arrange
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetModel(CreateWeights(), "games=5");

            // Act
            Assert.ThrowsException<FileNotFoundException>(() => registry.Load(TempPath()));

            // Assert
            Assert.AreEqual(CreateWeights(), registry.GetWeights());
            Assert.AreEqual("games=5", registry.ModelConfig);
        }

        // Weights 0 = 0.25, 100 = -1.5, 388 = 3.
        private static ISparseVector CreateWeights()
        {
            var weights = new SparseVector(389);
            weights.Set(0, 0.25);
            weights.Set(100, -1.5);
            weights.Set(388, 3.0);
            return weights;
        }

        private static string TempPath()
        {
            return Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".weights");
        }

        private static void AssertDefaultConfig(ExperimentConfig config)
        {
            ExperimentConfig expected = ExperimentConfig.Default;
            Assert.AreEqual(expected.Games, config.Games);
            Assert.AreEqual(expected.AlphaStart, config.AlphaStart);
            Assert.AreEqual(expected.AlphaEnd, config.AlphaEnd);
            Assert.AreEqual(expected.EpsilonStart, config.EpsilonStart);
            Assert.AreEqual(expected.EpsilonEnd, config.EpsilonEnd);
            Assert.AreEqual(expected.ControlInterval, config.ControlInterval);
            Assert.AreEqual(expected.ControlGames, config.ControlGames);
            Assert.AreEqual(expected.HeuristicScale, config.HeuristicScale);
            Assert.AreEqual(expected.Seed, config.Seed);
        }

        // Asserts that SetModel throws exactly T and keeps the active model.
        private static void AssertSetModelRejected<T>(ISparseVector weights, string modelConfig)
            where T : Exception
        {
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetModel(CreateWeights(), "games=5");
            Assert.ThrowsException<T>(() => registry.SetModel(weights, modelConfig));
            Assert.AreEqual(CreateWeights(), registry.GetWeights());
            Assert.AreEqual("games=5", registry.ModelConfig);
        }

        // Writes the text to a temporary file and asserts that Load throws InvalidDataException and keeps the model.
        private static void AssertLoadRejected(string text)
        {
            ModelRegistry registry = ModelRegistry.Instance;
            registry.SetModel(CreateWeights(), "games=5");
            string path = TempPath();
            File.WriteAllText(path, text);
            try
            {
                Assert.ThrowsException<InvalidDataException>(() => registry.Load(path));
                Assert.AreEqual(CreateWeights(), registry.GetWeights());
                Assert.AreEqual("games=5", registry.ModelConfig);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
