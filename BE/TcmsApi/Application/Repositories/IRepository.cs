namespace Application.Repositories
{
    public interface IRepository<TEntity, TFilter>
    {
        ISorter<TEntity> Sorter { get; set; }
        IFilterHandler<TEntity, TFilter> Filter { get; set; }
        Task<TEntity> GetAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync(QueryString<TFilter> query);
        Task<TEntity> CreateAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(int id);
    }
}
