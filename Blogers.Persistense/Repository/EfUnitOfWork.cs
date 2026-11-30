using Abp.Domain.Uow;
using Blogers.Persistense.Data;
using System;
using System.Collections.Generic;
using System.Text;
using IUnitOfWork = Blogers.Domain.Abstractions.IUnitOfWork;

namespace Blogers.Persistense.Repository
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;
        private readonly Lazy<IRepository<Bloger>> blogerRepository;
        private readonly Lazy<IRepository<Story>> storyRepository;

        public EfUnitOfWork(AppDbContext context)
        {
            this.context = context;
            blogerRepository = new Lazy<IRepository<Bloger>>(() =>
                new EfRepository<Bloger>(context));
            storyRepository = new Lazy<IRepository<Story>>(() =>
                new EfRepository<Story>(context));
        }

        public IRepository<Bloger> BlogerRepository
            => blogerRepository.Value;

        public IRepository<Story> StoryRepository
            => storyRepository.Value;

        public async Task SaveAllAsync() =>
         await context.SaveChangesAsync();

        public async Task CreateDataBaseAsync() =>
         await context.Database.EnsureCreatedAsync();

        public async Task DeleteDataBaseAsync() =>
         await context.Database.EnsureDeletedAsync();
    }
}
