using RecruitmentAgency.Models;
using Xunit;

namespace RecruitmentAgency.Tests;

public class CandidateTests
{
    [Fact]
    public void Constructor_ValidData_CreatesActiveCandidate()
    {
        Candidate c = TestData.NewCandidate();

        Assert.Equal(CandidateStatus.Active, c.Status);
    }

    [Fact]
    public void Constructor_EmptyLastName_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestData.NewCandidate(lastName: " "));
    }

    [Fact]
    public void Constructor_NegativeExperience_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestData.NewCandidate(experience: -1));
    }

    [Fact]
    public void Constructor_BirthDateInFuture_Throws()
    {
        DateTime future = DateTime.Today.AddDays(1);

        Assert.Throws<ArgumentException>(() => TestData.NewCandidate(birthDate: future));
    }

    [Fact]
    public void Constructor_NoPhoneAndNoEmail_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Candidate("Иванов", "Иван", "", "адрес", "", "",
            Gender.Male, new DateTime(1990, 1, 1), Education.Higher, "Бухгалтер", 1, 0, "Центральный"));
    }

    [Fact]
    public void Age_BirthdayNotYetThisYear_IsOneLess()
    {
        // Родился ровно 30 лет назад, но завтра: день рождения в этом году ещё не наступил
        DateTime birth = DateTime.Today.AddYears(-30).AddDays(1);
        Candidate c = TestData.NewCandidate(birthDate: birth);

        Assert.Equal(29, c.Age);
    }

    [Fact]
    public void Age_BirthdayToday_CountsFullYear()
    {
        DateTime birth = DateTime.Today.AddYears(-30);
        Candidate c = TestData.NewCandidate(birthDate: birth);

        Assert.Equal(30, c.Age);
    }

    [Fact]
    public void MarkHired_ChangesStatusToHired()
    {
        Candidate c = TestData.NewCandidate();

        c.MarkHired();

        Assert.Equal(CandidateStatus.Hired, c.Status);
    }

    [Fact]
    public void MarkHired_WhenAlreadyHired_Throws()
    {
        Candidate c = TestData.NewCandidate();
        c.MarkHired();

        Assert.Throws<InvalidOperationException>(() => c.MarkHired());
    }

    [Fact]
    public void MarkDeleted_ChangesStatusToDeleted()
    {
        Candidate c = TestData.NewCandidate();

        c.MarkDeleted();

        Assert.Equal(CandidateStatus.Deleted, c.Status);
    }
}
