using Application;
using Application.Filters;
using Application.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Repositories
{
    public class ComponentRepository : IRepository<Component, ComponentFilter>
    {
        private readonly ComponentDbContext _context;
        public ISorter<Component> Sorter { get; set; }
        public IFilterHandler<Component, ComponentFilter> Filter { get; set; }

        public ComponentRepository(ComponentDbContext context, ISorter<Component> sorter, IFilterHandler<Component, ComponentFilter> filter)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));
            Filter = filter ?? throw new ArgumentNullException(nameof(filter));
        }

        public async Task<Component> CreateAsync(Component entity)
        {
            var rule = await _context.Rules.SingleOrDefaultAsync(_ => _.UniqueNumber == entity.UniqueNumber);

            if (rule == null)
            {
                throw new NotFoundException($"Cannot create a component with unknown unique number type as '{entity.UniqueNumber}'");
            }

            if (!rule.IsQuantityAssignable && entity.Quantity != null)
            {
                throw new QuantityMismatchException($"Cannot assign quantity to a component of type '{rule.Name}'");
            }

            entity.Rule = rule;

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    await _context.Components.AddAsync(entity);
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
            var component = await _context.Components.SingleOrDefaultAsync(_ => _.Id == id) ??
                throw new NotFoundException(id);

            _context.Components.Remove(component);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Component>> GetAllAsync(QueryString<ComponentFilter> query)
        {
            var components = _context.Components.AsQueryable().Include(_ => _.Rule).AsNoTracking();

            Filter.Apply(ref components, query.Filter);
            Sorter.Apply(ref components, query.SortField, query.Order);

            components = components.Skip((query.Page - 1) * query.Size).Take(query.Size);

            return await components.ToListAsync();
        }

        public async Task<Component> GetAsync(int id)
        {
            var component = await _context.Components.SingleOrDefaultAsync(_ => _.Id == id) ??
                throw new NotFoundException(id);

            return component;
        }

        public async Task UpdateAsync(Component entity)
        {
            var original = await _context.Components.AsQueryable().Include(_ => _.Rule)
                .SingleOrDefaultAsync(_ => _.Id == entity.Id) ?? throw new NotFoundException(entity.Id);

            if (!original.Rule.IsQuantityAssignable && entity.Quantity != null)
            {
                throw new QuantityMismatchException($"Cannot assign quantity to a component of type '{original.Rule.Name}'");
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    original.Title = entity.Title;
                    original.Quantity = entity.Quantity;
                    original.Comment = entity.Comment;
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
