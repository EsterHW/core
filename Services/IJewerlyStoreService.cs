namespace core.Services;

public interface IJewerlyStoreService
{
    IEnumerable<JewerlyStore> GetAll();
    JewerlyStore? GetById(int id);
    JewerlyStore Add(JewerlyStore item);
    JewerlyStore? Update(int id, JewerlyStore updatedItem);
    bool Delete(int id);
}
