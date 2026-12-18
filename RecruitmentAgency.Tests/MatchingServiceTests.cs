using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;
using Xunit;

namespace RecruitmentAgency.Tests;

public class MatchingServiceTests
{
    [Fact]
    public void FindForVacancy_SuitableCandidate_IsFound()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate());
        Vacancy vacancy = TestData.NewVacancy();
        store.AddVacancy(vacancy);

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Single(result);
    }

    [Fact]
    public void FindForVacancy_DifferentDistrict_NotFound()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate(district: "Северный"));
        Vacancy vacancy = TestData.NewVacancy(district: "Центральный");
        store.AddVacancy(vacancy);

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Empty(result);
    }

    [Fact]
    public void FindForVacancy_SalaryTooHigh_NotFound()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate(minSalary: 90000));
        Vacancy vacancy = TestData.NewVacancy(salary: 50000);
        store.AddVacancy(vacancy);

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Empty(result);
    }

    [Fact]
    public void FindForVacancy_NotEnoughExperience_NotFound()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate(experience: 1));
        Vacancy vacancy = TestData.NewVacancy(minExperience: 3);
        store.AddVacancy(vacancy);

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Empty(result);
    }

    [Fact]
    public void FindForVacancy_WrongGender_NotFound()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate(gender: Gender.Male));
        Vacancy vacancy = TestData.NewVacancy(requiredGender: Gender.Female);
        store.AddVacancy(vacancy);

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Empty(result);
    }

    [Fact]
    public void FindForVacancy_DeletedCandidate_NotFound()
    {
        DataStore store = TestData.NewStore();
        Candidate c = TestData.NewCandidate();
        store.AddCandidate(c);
        c.MarkDeleted();
        Vacancy vacancy = TestData.NewVacancy();
        store.AddVacancy(vacancy);

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Empty(result);
    }

    [Fact]
    public void FindForVacancy_ClosedVacancy_ReturnsNobody()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate());
        Vacancy vacancy = TestData.NewVacancy();
        store.AddVacancy(vacancy);
        vacancy.Close();

        List<Candidate> result = new MatchingService(store).FindForVacancy(vacancy);

        Assert.Empty(result);
    }

    [Fact]
    public void SearchCandidates_ByPositionPart_FindsOnlyMatching()
    {
        DataStore store = TestData.NewStore();
        store.AddCandidate(TestData.NewCandidate(lastName: "Петров", position: "Бухгалтер"));
        store.AddCandidate(TestData.NewCandidate(lastName: "Сидоров", position: "Водитель"));

        List<Candidate> result = new MatchingService(store).SearchCandidates("бух", null, null);

        Assert.Single(result);
        Assert.Equal("Петров", result[0].LastName);
    }
}
