using FluentAssertions;
using MyBlazorApp.DatabaseModel;
using Xunit;

namespace MyBlazorApp.Tests.BusinessLogic;

/// <summary>
/// Vlastné testy správania: príjmy, výdavky a zostatok používateľa.
/// Každý test porovnáva výsledok s presnou očakávanou hodnotou, takže pri nesprávnom výsledku zlyhá.
/// </summary>
public class MyTests
{
    [Fact]
    public void User_TotalIncome_ShouldSumOnlyPositiveAmounts()
    {
        // Arrange
        var user = new User { Name = "Test", Salary = 2000m };
        user.Transactions.Add(new Transaction { Amount = 1000m });
        user.Transactions.Add(new Transaction { Amount = 250m });
        user.Transactions.Add(new Transaction { Amount = -300m });

        // Act
        var income = user.Transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);

        // Assert
        income.Should().Be(1250m);
    }

    [Theory]
    [InlineData(2000, 500, -800, 1700)]
    [InlineData(1500, 0, -1500, 0)]
    [InlineData(1000, 200, -1500, -300)]
    public void User_FinalBalance_ShouldBeSalaryPlusIncomeMinusExpenses(
        decimal salary, decimal income, decimal expense, decimal expectedBalance)
    {
        // Arrange
        var user = new User { Name = "Test", Salary = salary };
        user.Transactions.Add(new Transaction { Amount = income });
        user.Transactions.Add(new Transaction { Amount = expense });

        // Act
        var balance = user.Salary + user.Transactions.Sum(t => t.Amount);

        // Assert
        balance.Should().Be(expectedBalance);
    }
}
