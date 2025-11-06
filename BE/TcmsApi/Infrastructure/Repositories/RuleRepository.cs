using Application;
using Application.Filters;
using Application.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RuleRepository : IRepository<Rule, DefaultFilter>
    {
        private readonly ComponentDbContext _context;
        public ISorter<Rule> Sorter { get; set; }
        public IFilterHandler<Rule, DefaultFilter> Filter { get; set; }

        public RuleRepository(ComponentDbContext context, ISorter<Rule> sorter, IFilterHandler<Rule, DefaultFilter> filter)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));
            Filter = filter ?? throw new ArgumentNullException(nameof(filter));
        }

        public async Task<Rule> CreateAsync(Rule entity)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    await _context.Rules.AddAsync(entity);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }

            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var rule = await _context.Rules.FirstOrDefaultAsync(_ => _.Id == id) ??
                throw new NotFoundException(id);
            
            _context.Rules.Remove(rule);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Rule>> GetAllAsync(QueryString<DefaultFilter> query)
        {
            var rules = _context.Rules.AsQueryable().AsNoTracking();

            Filter.Apply(ref rules, query.Filter);
            Sorter.Apply(ref rules, query.SortField, query.Order);

            rules = rules.Skip((query.Page - 1) * query.Size).Take(query.Size);

            return await rules.ToListAsync();
        }

        public async Task<Rule> GetAsync(int id)
        {
            var rule = await _context.Rules.AsQueryable().FirstOrDefaultAsync(_ => _.Id == id) ??
                throw new NotFoundException(id);

            return rule;
        }

        public async Task UpdateAsync(Rule entity)
        {
            var original = await _context.Rules.FirstOrDefaultAsync(_ => _.Id == entity.Id) ??
                throw new NotFoundException(entity.Id);

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    original.Name = entity.Name;
                    original.UniqueNumber = entity.UniqueNumber;
                    original.UpdatedOn = DateTime.Now;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
        }
    }
}
