using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using DTOs.Request.Reward;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class RewardServiceTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IRewardService _rewardService = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        var rewardRepository = new RewardRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RewardProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _rewardService = new RewardService(rewardRepository, mapper);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<RewardService>(_rewardService);
    }

    [TestMethod]
    public void GetRewards_ShouldReturnEmptyList_WhenNoRewards()
    {
        var rewards = _rewardService.GetRewards();

        Assert.IsNotNull(rewards);
        Assert.AreEqual(0, rewards.Count());
    }

    [TestMethod]
    public void AddReward_ShouldAddReward()
    {
        var _rewardExample = new RewardCreationDTO
        {
            Name = "Example",
            Description = "Example",
            Cost = 100,
            Quantity = 100,
            MembershipLevelRequired = "Premium"
        };

        _rewardService.AddReward(_rewardExample);
        var rewards = _rewardService.GetRewards();

        Assert.AreEqual(1, rewards.Count());
        Assert.IsTrue(rewards.Any(u => u.Name == "Example"));
    }

    [TestMethod]
    public void GetRewardById_ShouldReturnRewardDetail()
    {
        var _rewardExample = new RewardCreationDTO
        {
            Name = "Example",
            Description = "Example",
            Cost = 100,
            Quantity = 100,
            MembershipLevelRequired = "Premium"
        };

        var rewardId = _rewardService.AddReward(_rewardExample);
        var result = _rewardService.GetRewardById(rewardId);

        Assert.AreEqual("Example", result.Name);
    }
}
