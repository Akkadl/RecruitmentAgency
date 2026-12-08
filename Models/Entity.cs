namespace RecruitmentAgency.Models;
// Entity это абстрактный базовый класс всех сущностей системы, он задаёт уникальный идентификатор
public abstract class Entity
{
    public int Id{ get; private set; }
}