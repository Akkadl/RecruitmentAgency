using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;
using Xunit;

namespace RecruitmentAgency.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_CorrectPassword_IsTrue()
    {
        string salt = PasswordHasher.GenerateSalt();
        string hash = PasswordHasher.Hash("secret123", salt);

        Assert.True(PasswordHasher.Verify("secret123", salt, hash));
    }

    [Fact]
    public void Verify_WrongPassword_IsFalse()
    {
        string salt = PasswordHasher.GenerateSalt();
        string hash = PasswordHasher.Hash("secret123", salt);

        Assert.False(PasswordHasher.Verify("other456", salt, hash));
    }

    [Fact]
    public void Hash_DoesNotContainPassword()
    {
        string salt = PasswordHasher.GenerateSalt();

        string hash = PasswordHasher.Hash("secret123", salt);

        Assert.DoesNotContain("secret123", hash);
    }

    [Fact]
    public void GenerateSalt_ReturnsDifferentValues()
    {
        Assert.NotEqual(PasswordHasher.GenerateSalt(), PasswordHasher.GenerateSalt());
    }
}

public class AuthServiceTests
{
    [Fact]
    public void Register_ShortPassword_Throws()
    {
        AuthService auth = new AuthService(TestData.NewStore());

        Assert.Throws<ArgumentException>(() => auth.Register("admin", "123", UserRole.Admin));
    }

    [Fact]
    public void Register_DuplicateLogin_Throws()
    {
        AuthService auth = new AuthService(TestData.NewStore());
        auth.Register("admin", "secret123", UserRole.Admin);

        Assert.Throws<InvalidOperationException>(() => auth.Register("admin", "another456", UserRole.Employee));
    }

    [Fact]
    public void Login_CorrectCredentials_ReturnsUser()
    {
        AuthService auth = new AuthService(TestData.NewStore());
        auth.Register("admin", "secret123", UserRole.Admin);

        User? user = auth.Login("admin", "secret123");

        Assert.NotNull(user);
    }

    [Fact]
    public void Login_WrongPassword_ReturnsNull()
    {
        AuthService auth = new AuthService(TestData.NewStore());
        auth.Register("admin", "secret123", UserRole.Admin);

        Assert.Null(auth.Login("admin", "wrongpass"));
    }

    [Fact]
    public void Login_UnknownLogin_ReturnsNull()
    {
        AuthService auth = new AuthService(TestData.NewStore());

        Assert.Null(auth.Login("nobody", "secret123"));
    }
}

public class NumberServiceTests
{
    [Fact]
    public void NextContractNumber_EmptyStore_StartsFromOne()
    {
        NumberService numbers = new NumberService(TestData.NewStore());

        Assert.Equal("1/2026", numbers.NextContractNumber(new DateTime(2026, 3, 1)));
    }

    [Fact]
    public void NextContractNumber_AfterOneContract_IsTwo()
    {
        DataStore store = TestData.NewStore();
        store.AddContract(new Contract("1/2026", new DateTime(2026, 2, 1), 1));
        NumberService numbers = new NumberService(store);

        Assert.Equal("2/2026", numbers.NextContractNumber(new DateTime(2026, 3, 1)));
    }

    [Fact]
    public void NextContractNumber_NewYear_StartsFromOneAgain()
    {
        DataStore store = TestData.NewStore();
        store.AddContract(new Contract("1/2026", new DateTime(2026, 2, 1), 1));
        NumberService numbers = new NumberService(store);

        Assert.Equal("1/2027", numbers.NextContractNumber(new DateTime(2027, 1, 10)));
    }
}

public class WorkflowTests
{
    [Fact]
    public void Hire_ChangesCandidateStatusAndClosesVacancy()
    {
        DataStore store = TestData.NewStore();
        Candidate candidate = TestData.NewCandidate();
        Vacancy vacancy = TestData.NewVacancy();
        store.AddCandidate(candidate);
        store.AddVacancy(vacancy);

        new PlacementService(store).Hire(candidate, vacancy, 10000, DateTime.Today);

        Assert.Equal(CandidateStatus.Hired, candidate.Status);
        Assert.True(vacancy.IsClosed);
    }

    [Fact]
    public void RegisterJobRequest_CreatesReceiptWithNumber()
    {
        DataStore store = TestData.NewStore();
        Candidate candidate = TestData.NewCandidate();
        store.AddCandidate(candidate);
        RegistrationService registration = new RegistrationService(store, new NumberService(store));

        Receipt receipt = registration.RegisterJobRequest(candidate, 500, new DateTime(2026, 4, 1));

        Assert.Equal("1/2026", receipt.Number);
        Assert.Single(store.JobRequests);
    }

    [Fact]
    public void RegisterJobRequest_DeletedCandidate_Throws()
    {
        DataStore store = TestData.NewStore();
        Candidate candidate = TestData.NewCandidate();
        store.AddCandidate(candidate);
        candidate.MarkDeleted();
        RegistrationService registration = new RegistrationService(store, new NumberService(store));

        Assert.Throws<InvalidOperationException>(() => registration.RegisterJobRequest(candidate, 500, DateTime.Today));
    }

    [Fact]
    public void Add_AssignsSequentialIds()
    {
        DataStore store = TestData.NewStore();
        Candidate first = TestData.NewCandidate(lastName: "Первый");
        Candidate second = TestData.NewCandidate(lastName: "Второй");

        store.AddCandidate(first);
        store.AddCandidate(second);

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }
}
