namespace Project.Core.Data.Security.Interfaces
{
    public interface ICommonRepository
    {
        void Create();
        void Update();
        void Delete();
        void GetAll();
       // IEnumerable<T> GetAll();
    }
}
