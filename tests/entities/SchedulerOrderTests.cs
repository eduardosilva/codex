using Codex.Entities;

namespace Codex.Tests.Entities;
public class ScheduledOrderTests
{
    [Fact]
    public void CanGenerateOrder_MonthlyScheduler_Valid()
    {
        // Arrange
        var order1 = new Order { CreateDate = DateTime.UtcNow.AddMonths(-1) };
        var order2 = new Order { CreateDate = DateTime.UtcNow.AddMonths(-2) };
        var orders = new List<Order> { order1, order2 };
        var scheduledOrder = new ScheduledOrder
        {
            SchedulerType = SchedulerType.Monthly,
            Orders = orders
        };

        // Act
        bool canGenerateOrder = scheduledOrder.CanGenerateOrder();

        // Assert
        Assert.True(canGenerateOrder);
    }

    [Fact]
    public void CanGenerateOrder_MonthlyScheduler_Invalid()
    {
        // Arrange
        var order1 = new Order { CreateDate = DateTime.UtcNow };
        var order2 = new Order { CreateDate = DateTime.UtcNow.AddMonths(-1) };
        var orders = new List<Order> { order1, order2 };
        var scheduledOrder = new ScheduledOrder
        {
            SchedulerType = SchedulerType.Monthly,
            Orders = orders
        };

        // Act
        bool canGenerateOrder = scheduledOrder.CanGenerateOrder();

        // Assert
        Assert.False(canGenerateOrder);
    }

    [Fact]
    public void CanGenerateOrder_WeeklyScheduler_Valid()
    {
        // Arrange
        var order1 = new Order { CreateDate = DateTime.UtcNow.AddDays(-7) };
        var order2 = new Order { CreateDate = DateTime.UtcNow.AddDays(-14) };
        var orders = new List<Order> { order1, order2 };
        var scheduledOrder = new ScheduledOrder
        {
            SchedulerType = SchedulerType.Weekly,
            Orders = orders
        };

        // Act
        bool canGenerateOrder = scheduledOrder.CanGenerateOrder();

        // Assert
        Assert.True(canGenerateOrder);
    }

    [Fact]
    public void CanGenerateOrder_WeeklyScheduler_Invalid()
    {
        // Arrange
        var order1 = new Order { CreateDate = DateTime.UtcNow };
        var order2 = new Order { CreateDate = DateTime.UtcNow.AddDays(-7) };
        var orders = new List<Order> { order1, order2 };
        var scheduledOrder = new ScheduledOrder
        {
            SchedulerType = SchedulerType.Weekly,
            Orders = orders
        };

        // Act
        bool canGenerateOrder = scheduledOrder.CanGenerateOrder();

        // Assert
        Assert.False(canGenerateOrder);
    }
}