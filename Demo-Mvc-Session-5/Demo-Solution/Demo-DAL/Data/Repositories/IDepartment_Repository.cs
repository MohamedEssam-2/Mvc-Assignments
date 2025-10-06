
namespace Demo_DAL.Data.Repositories
{
    public interface IDepartment_Repository
    {
        int Add(Department department);
        IEnumerable<Department> GetAll(bool withtracking = false);
        Department? GetById(int id);
        int Remove(Department department);
        int Update(Department department);
    }
}