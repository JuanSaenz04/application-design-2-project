using Microsoft.Extensions.Logging;
using Moq;
using Services.Exceptions;
using Services.Interfaces;
using Services.RankingStrategies;
using Services.Test.Helpers;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class DynamicRankingStrategyRegistryTests
{
    private Mock<ILogger<DynamicRankingStrategyRegistry>> _loggerMock = null!;
    private Mock<IRankingStrategy> _strategy1Mock = null!;
    private Mock<IRankingStrategy> _strategy2Mock = null!;
    private string _testPluginsPath = null!;

    [TestInitialize]
    public void Setup()
    {
        _loggerMock = new();
        _strategy1Mock = new();
        _strategy1Mock.Setup(s => s.Name).Returns("Strategy1");
        _strategy2Mock = new();
        _strategy2Mock.Setup(s => s.Name).Returns("Strategy2");

        _testPluginsPath = Path.Combine(Path.GetTempPath(), $"TestPlugins_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testPluginsPath);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_testPluginsPath))
        {
            Thread.Sleep(500); // Ensure all file handles are released
            try
            {
                Directory.Delete(_testPluginsPath, recursive: true);
            }
            catch
            {
                // Ignore cleanup failures
            }
        }
    }

    [TestMethod]
    public void Constructor_ShouldInitializeWithProvidedStrategies()
    {
        var strategies = new List<IRankingStrategy> { _strategy1Mock.Object, _strategy2Mock.Object };

        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object);

        var allNames = registry.GetAllStrategyNames().ToList();
        Assert.AreEqual(2, allNames.Count);
        Assert.IsTrue(allNames.Contains("Strategy1"));
        Assert.IsTrue(allNames.Contains("Strategy2"));
    }

    [TestMethod]
    public void GetStrategy_ExistingStrategyName_ReturnsStrategy()
    {
        var strategies = new[] { _strategy1Mock.Object, _strategy2Mock.Object };
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object);

        var result = registry.GetStrategy("Strategy1");

        Assert.AreEqual(_strategy1Mock.Object, result);
    }

    [TestMethod]
    public void GetStrategy_CaseInsensitive_ReturnsStrategy()
    {
        var strategies = new[] { _strategy1Mock.Object };
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object);

        var result = registry.GetStrategy("strategy1");

        Assert.AreEqual(_strategy1Mock.Object, result);
    }

    [TestMethod]
    public void GetStrategy_NonExistentStrategy_ThrowsInvalidStrategyNameException()
    {
        var strategies = new[] { _strategy1Mock.Object };
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object);

        Assert.ThrowsException<InvalidStrategyNameException>(() => registry.GetStrategy("NonExistent"));
    }

    [TestMethod]
    public void GetAllStrategyNames_ReturnsAllNames()
    {
        var strategies = new[] { _strategy1Mock.Object, _strategy2Mock.Object };
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object);

        var names = registry.GetAllStrategyNames().ToList();

        Assert.AreEqual(2, names.Count);
        CollectionAssert.Contains(names, "Strategy1");
        CollectionAssert.Contains(names, "Strategy2");
    }

    [TestMethod]
    public void Constructor_NoPluginsDirectory_LogsWarning()
    {
        var strategies = new[] { _strategy1Mock.Object };

        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Plugins directory does not exist")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [TestMethod]
    public void DynamicLoading_ShouldLoadStrategiesFromPluginsDirectory()
    {
        DynamicAssemblyBuilder.CreateTestPluginDll(
            _testPluginsPath,
            "TestPluginAssembly",
            "TestStrategy");

        var strategies = Array.Empty<IRankingStrategy>();
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object, _testPluginsPath);

        var strategy = registry.GetStrategy("TestStrategy");

        Assert.IsNotNull(strategy);
        Assert.AreEqual("TestStrategy", strategy.Name);
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Loaded strategy: TestStrategy")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    [TestMethod]
    public void DynamicLoading_InvalidDll_LogsErrorAndContinues()
    {
        DynamicAssemblyBuilder.CreateTestPluginDll(
            _testPluginsPath,
            "ValidPlugin",
            "ValidStrategy");

        var invalidDllPath = Path.Combine(_testPluginsPath, "InvalidPlugin.dll");
        File.WriteAllText(invalidDllPath, "INVALID DLL CONTENT");

        var strategies = Array.Empty<IRankingStrategy>();
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object, _testPluginsPath);
        var loadedNames = registry.GetAllStrategyNames().ToList();

        Assert.AreEqual(1, loadedNames.Count);
        Assert.IsTrue(loadedNames.Contains("ValidStrategy"));

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to load strategies")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    [TestMethod]
    public void DynamicLoading_AssembliesWithMultipleTypeKinds_OnlyLoadsConcreteStrategies()
    {
        DynamicAssemblyBuilder.CreateTestPluginDll(
            _testPluginsPath,
            "MixedPlugin",
            "ConcreteStrategy",
            TestTypeKind.ConcreteStrategy);
        DynamicAssemblyBuilder.CreateTestPluginDll(
            _testPluginsPath,
            "InterfacePlugin",
            "InterfaceType",
            TestTypeKind.Interface);
        DynamicAssemblyBuilder.CreateTestPluginDll(
            _testPluginsPath,
            "AbstractPlugin",
            "AbstractStrategy",
            TestTypeKind.AbstractClass);
        DynamicAssemblyBuilder.CreateTestPluginDll(
            _testPluginsPath,
            "UnrelatedPlugin",
            "UnrelatedClass",
            TestTypeKind.UnrelatedClass);

        var strategies = Array.Empty<IRankingStrategy>();
        var registry = new DynamicRankingStrategyRegistry(strategies, _loggerMock.Object, _testPluginsPath);
        var loadedNames = registry.GetAllStrategyNames().ToList();

        Assert.AreEqual(1, loadedNames.Count);
        Assert.IsTrue(loadedNames.Contains("ConcreteStrategy"));
    }
}
