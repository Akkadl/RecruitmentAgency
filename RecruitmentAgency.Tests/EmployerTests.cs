using RecruitmentAgency.Models;
using Xunit;

namespace RecruitmentAgency.Tests;

public class EmployerTests
{
    [Fact]
    public void Constructor_ValidData_CreatesEmployer()
    {
        Employer e = new Employer("ООО Ромашка", "ООО", "частная", "адрес", "123456", "", "Петров П.П.");

        Assert.Equal("ООО Ромашка", e.Name);
    }

    [Fact]
    public void Constructor_EmptyName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Employer(" ", "ООО", "частная", "адрес", "123456", "", "Петров П.П."));
    }

    [Fact]
    public void Constructor_NoPhoneAndNoEmail_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Employer("ООО Ромашка", "ООО", "частная", "адрес", "", "", "Петров П.П."));
    }
}
