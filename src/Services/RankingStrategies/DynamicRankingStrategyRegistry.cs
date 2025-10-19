using System.Reflection;
using Microsoft.Extensions.Logging;
using Services.Exceptions;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class DynamicRankingStrategyRegistry : IRankingStrategyRegistry
{
    private readonly IDictionary<string, IRankingStrategy> _strategies;
    private readonly ILogger<DynamicRankingStrategyRegistry> _logger;
    private readonly FileSystemWatcher? _watcher;
    private readonly string _pluginsPath;

    public DynamicRankingStrategyRegistry(
        IEnumerable<IRankingStrategy> strategies,
        ILogger<DynamicRankingStrategyRegistry> logger)
        : this(strategies, logger, "Plugins")
    {
    }

    public DynamicRankingStrategyRegistry(
        IEnumerable<IRankingStrategy> strategies,
        ILogger<DynamicRankingStrategyRegistry> logger,
        string pluginsPath)
    {
        _logger = logger;
        _pluginsPath = Path.Combine(AppContext.BaseDirectory, pluginsPath);

        _strategies = strategies.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);

        ScanAndLoadStrategies();

        if (Directory.Exists(_pluginsPath))
        {
            _watcher = new FileSystemWatcher(_pluginsPath, "*.dll")
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
            };
            _watcher.Changed += OnPluginChanged;
            _watcher.Created += OnPluginChanged;
            _watcher.Deleted += OnPluginChanged;
            _watcher.Renamed += OnPluginChanged;
            _watcher.EnableRaisingEvents = true;
        }
        else
        {
            _logger.LogWarning($"Plugins directory does not exist: {_pluginsPath}");
        }
    }

    private void OnPluginChanged(object sender, FileSystemEventArgs e)
    {
        _logger.LogInformation($"Plugin directory changed: {e.ChangeType} {e.FullPath}");
        ScanAndLoadStrategies();
    }

    private void ScanAndLoadStrategies()
    {
        if (!Directory.Exists(_pluginsPath))
        {
            return;
        }

        var dllFiles = Directory.GetFiles(_pluginsPath, "*.dll");
        foreach (var dll in dllFiles)
        {
            try
            {
                var assembly = Assembly.LoadFrom(dll);
                var strategyTypes = assembly.GetExportedTypes()
                    .Where(t => typeof(IRankingStrategy).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach (var type in strategyTypes)
                {
                    if (Activator.CreateInstance(type) is IRankingStrategy strategy)
                    {
                        _strategies.TryAdd(strategy.Name, strategy);
                        _logger.LogInformation($"Loaded strategy: {strategy.Name} from {dll}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to load strategies from {dll}: {ex.Message}");
            }
        }
    }

    public IEnumerable<string> GetAllStrategyNames() => _strategies.Keys;

    public IRankingStrategy GetStrategy(string strategyName)
    {
        if (_strategies.TryGetValue(strategyName, out var strategy))
        {
            return strategy;
        }

        throw new InvalidStrategyNameException(strategyName);
    }
}
