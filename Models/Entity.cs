namespace RecruitmentAgency.Models;

public abstract class Entity
{
    public int Id { get; private set; }

    internal void SetId(int id)
    {
        Id = id;
    }
}