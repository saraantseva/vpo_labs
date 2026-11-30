using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace Blogers.Persistense.Repository
{
    [ExcludeFromCodeCoverage]
    public class FakeStoryRepository : IRepository<Story>
    {
        private readonly List<Story> stories;

        public FakeStoryRepository()
        {
            stories = new List<Story>();

            var s1 = new Story("24 часа челлендж: делаю лабы в бугор", 5, 25, 1);
            var s2 = new Story("Почему сладкое вредно", 15, 25, 1);
            var s3 = new Story("Мяумяумяу", 5, 25, 2);

            stories.Add(s1);
            stories.Add(s2);
            stories.Add(s3);
        }

        public async Task<IReadOnlyList<Story>> ListAllAsync(CancellationToken cancellationToken = default)
        {
            return await Task.Run(() => stories, cancellationToken);
        }

        public async Task<Story?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default,
            params Expression<Func<Story, object>>[]? includesProperties)
        {
            var story = await Task.Run(() => stories.FirstOrDefault(s => s.BlogerId == id), cancellationToken);
            return story;
        }

        public async Task<IReadOnlyList<Story>> ListAsync(
            Expression<Func<Story, bool>>? filter,
            CancellationToken cancellationToken = default,
            params Expression<Func<Story, object>>[]? includesProperties)
        {
            IQueryable<Story> query = stories.AsQueryable();

            if (includesProperties != null && includesProperties.Any())
            {
                foreach (Expression<Func<Story, object>>? included in includesProperties)
                {
                    query = query.Include(included);
                }
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await Task.Run(() => query.ToList(), cancellationToken);
        }

        public Task AddAsync(Story entity, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();

        public Task UpdateAsync(Story entity, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();

        public Task DeleteAsync(Story entity, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();

        public Task<Story?> FirstOrDefaultAsync(Expression<Func<Story, bool>> filter, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();
    }
}