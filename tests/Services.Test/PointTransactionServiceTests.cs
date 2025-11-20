using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using Domain.Enums;
using DTOs.Request.Reward;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class PointTransactionServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IRepository<User> _userRepository = null!;
    private IRepository<PointTransaction> _transactionsRepository = null!;
    private IRepository<Reward> _rewardsRepository = null!;
    private IRepository<Score> _scoreRepository = null!;
    private IPointTransactionService _transactionService = null!;
    private IRewardService _rewardService = null!;

    private Guid AddTestTransactions()
    {
        var user1 = new User("Alice", "Smith", "alice@example.com", "Password123") { MembershipLevel = MembershipLevel.Standard };
        var user2 = new User("Bob", "Johnson", "bob@example.com", "Password456");

        _userRepository.Add(user1);
        _userRepository.Add(user2);
        _userRepository.Save();

        var tx1 = new PointTransaction
        {
            UserId = user1.UserId,
            Points = 100,
            Timestamp = DateTimeOffset.UtcNow.AddDays(-2),
            Reason = "Initial bonus",
            RankingStrategyName = "Default"
        };
        var tx2 = new PointTransaction
        {
            UserId = user1.UserId,
            Points = 50,
            Timestamp = DateTimeOffset.UtcNow.AddDays(-1),
            Reason = "Participation",
            RankingStrategyName = "Default"
        };

        var tx3 = new PointTransaction
        {
            UserId = user2.UserId,
            Points = 75,
            Timestamp = DateTimeOffset.UtcNow,
            Reason = "Referral",
            RankingStrategyName = "Default"
        };

        _transactionsRepository.Add(tx1);
        _transactionsRepository.Add(tx2);
        _transactionsRepository.Add(tx3);
        _transactionsRepository.Save();

        var s = new Score() { UserId = user1.UserId, AccumulatedPoints = 150 };

        _scoreRepository.Add(s);
        _scoreRepository.Save();

        return user1.UserId;
    }

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();

        _userRepository = new UserRepository(_context);
        _transactionsRepository = new PointTransactionRepository(_context);
        _rewardsRepository = new RewardRepository(_context);
        _scoreRepository = new ScoreRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PointTransactionProfile>();
            cfg.AddProfile<RewardProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _transactionService = new PointTransactionService(_transactionsRepository, _rewardsRepository, _userRepository, mapper);
        _rewardService = new RewardService(_rewardsRepository, mapper);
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
        Assert.IsInstanceOfType<PointTransactionService>(_transactionService);
    }

    [TestMethod]
    public void GetTransactionsForUser_ShouldReturnTransactions()
    {
        var user1Id = AddTestTransactions();

        var transactions = _transactionService.GetTransactionsForUser(user1Id).Transactions;

        Assert.AreEqual(2, transactions.Count());
        Assert.IsTrue(transactions.All(t => t.UserId == user1Id));
        Assert.IsTrue(transactions.Any(t => t.Reason == "Initial bonus"));
        Assert.IsTrue(transactions.Any(t => t.Reason == "Participation"));
    }

    [TestMethod]
    public void AddRewardTrade_ShouldAddTransaction()
    {
        var rewardId = _rewardService.AddReward(new RewardCreationDTO()
        {
            Name = "Free Coffee",
            Description = "Get a free coffee at our cafe.",
            Cost = 150,
            Quantity = 10,
            MembershipLevelRequired = "Standard"
        });

        var dto = new RewardIdDTO()
        {
            RewardId = rewardId
        };

        var user1Id = AddTestTransactions();

        _transactionService.AddRewardTrade(user1Id, dto);
        var transactions = _transactionService.GetTransactionsForUser(user1Id).Transactions;

        Assert.AreEqual(3, transactions.Count());
        Assert.IsTrue(transactions.Any(t => t.Points == -150));
    }

    [TestMethod]
    public void AddRewardTrade_WhenRewardDoesNotExist_ShouldThrowException()
    {
        var user1Id = AddTestTransactions();

        var dto = new RewardIdDTO()
        {
            RewardId = Guid.NewGuid()
        };

        Assert.ThrowsException<NotFoundException<Reward>>(() =>
        {
            _transactionService.AddRewardTrade(user1Id, dto);
        });
    }

    [TestMethod]
    public void AddRewardTrade_WhenUserDoesNotExist_ShouldThrowException()
    {
        var user1Id = Guid.NewGuid();

        var rewardId = _rewardService.AddReward(new RewardCreationDTO()
        {
            Name = "Free Coffee",
            Description = "Get a free coffee at our cafe.",
            Cost = 1,
            Quantity = 2,
            MembershipLevelRequired = "Standard"
        });

        var dto = new RewardIdDTO()
        {
            RewardId = rewardId
        };

        Assert.ThrowsException<NotFoundException<User>>(() =>
        {
            _transactionService.AddRewardTrade(user1Id, dto);
        });
    }

    [TestMethod]
    public void AddRewardTrade_WhenRewardQuantityIsZero_ShouldThrowException()
    {
        var rewardId = _rewardService.AddReward(new RewardCreationDTO()
        {
            Name = "Free Coffee",
            Description = "Get a free coffee at our cafe.",
            Cost = 150,
            Quantity = 0,
            MembershipLevelRequired = "Standard"
        });

        var dto = new RewardIdDTO()
        {
            RewardId = rewardId
        };

        var user1Id = AddTestTransactions();

        Assert.ThrowsException<NoRewardsLeftException>(() =>
        {
            _transactionService.AddRewardTrade(user1Id, dto);
        });
    }

    [TestMethod]
    public void AddRewardTrade_WhenUserDoesNotHaveEnoughPoints_ShouldThrowException()
    {
        var rewardId = _rewardService.AddReward(new RewardCreationDTO()
        {
            Name = "Free Coffee",
            Description = "Get a free coffee at our cafe.",
            Cost = 151,
            Quantity = 2,
            MembershipLevelRequired = "Standard"
        });

        var dto = new RewardIdDTO()
        {
            RewardId = rewardId
        };

        var user1Id = AddTestTransactions();

        Assert.ThrowsException<NotEnoughPointsException>(() =>
        {
            _transactionService.AddRewardTrade(user1Id, dto);
        });
    }

    [TestMethod]
    public void AddRewardTrade_WhenUserDoesNotHaveMembershipLevelRequired_ShouldThrowException()
    {
        var rewardId = _rewardService.AddReward(new RewardCreationDTO()
        {
            Name = "Free Coffee",
            Description = "Get a free coffee at our cafe.",
            Cost = 1,
            Quantity = 2,
            MembershipLevelRequired = "Premium"
        });

        var dto = new RewardIdDTO()
        {
            RewardId = rewardId
        };

        var user1Id = AddTestTransactions();

        Assert.ThrowsException<InsufficientMembershipException>(() =>
        {
            _transactionService.AddRewardTrade(user1Id, dto);
        });
    }

    [TestMethod]
    public void AddRewardTrade_ShouldSubstractOneToRewardQuantity()
    {
        var rewardId = _rewardService.AddReward(new RewardCreationDTO()
        {
            Name = "Free Coffee",
            Description = "Get a free coffee at our cafe.",
            Cost = 98,
            Quantity = 2,
            MembershipLevelRequired = "Standard"
        });

        var dto = new RewardIdDTO()
        {
            RewardId = rewardId
        };

        var user1Id = AddTestTransactions();

        _transactionService.AddRewardTrade(user1Id, dto);

        var reward = _rewardsRepository.GetById(rewardId);

        Assert.IsTrue(reward.Quantity == 1);
    }
}
