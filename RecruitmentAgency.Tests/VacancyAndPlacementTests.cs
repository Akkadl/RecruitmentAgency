using RecruitmentAgency.Models;
using Xunit;

namespace RecruitmentAgency.Tests;

public class VacancyTests
{
    [Fact]
    public void Constructor_ValidData_IsOpen()
    {
        Vacancy v = TestData.NewVacancy();

        Assert.False(v.IsClosed);
    }

    [Fact]
    public void Constructor_ZeroSalary_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestData.NewVacancy(salary: 0));
    }

    [Fact]
    public void Constructor_MinAgeGreaterThanMaxAge_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestData.NewVacancy(minAge: 50, maxAge: 30));
    }

    [Fact]
    public void Close_ClosesVacancy()
    {
        Vacancy v = TestData.NewVacancy();

        v.Close();

        Assert.True(v.IsClosed);
    }

    [Fact]
    public void Close_WhenAlreadyClosed_Throws()
    {
        Vacancy v = TestData.NewVacancy();
        v.Close();

        Assert.Throws<InvalidOperationException>(() => v.Close());
    }
}

public class PlacementTests
{
    private static readonly DateTime HireDate = new DateTime(2026, 1, 10);

    [Fact]
    public void NeedsReplacement_NotDismissed_IsFalse()
    {
        Placement p = new Placement(1, 1, HireDate, 10000);

        Assert.False(p.NeedsReplacement());
    }

    [Fact]
    public void NeedsReplacement_DismissedWithinThreeMonths_IsTrue()
    {
        Placement p = new Placement(1, 1, HireDate, 10000);

        p.Dismiss(HireDate.AddMonths(2));

        Assert.True(p.NeedsReplacement());
    }

    [Fact]
    public void NeedsReplacement_DismissedExactlyAtThreeMonths_IsTrue()
    {
        Placement p = new Placement(1, 1, HireDate, 10000);

        p.Dismiss(HireDate.AddMonths(3));

        Assert.True(p.NeedsReplacement());
    }

    [Fact]
    public void NeedsReplacement_DismissedAfterThreeMonths_IsFalse()
    {
        Placement p = new Placement(1, 1, HireDate, 10000);

        p.Dismiss(HireDate.AddMonths(3).AddDays(1));

        Assert.False(p.NeedsReplacement());
    }

    [Fact]
    public void Dismiss_BeforeHireDate_Throws()
    {
        Placement p = new Placement(1, 1, HireDate, 10000);

        Assert.Throws<ArgumentException>(() => p.Dismiss(HireDate.AddDays(-1)));
    }

    [Fact]
    public void MarkFeePaid_Twice_Throws()
    {
        Placement p = new Placement(1, 1, HireDate, 10000);
        p.MarkFeePaid();

        Assert.Throws<InvalidOperationException>(() => p.MarkFeePaid());
    }
}
