using Microsoft.EntityFrameworkCore;
using GlobalProcurement.Application.Absrtacts.Repositories;
using   GlobalProcurement.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Persistence.Concreters.Repositories
{
    public class WriteRepository<T> : IWriteRepository<T> where T : class, new()
    {
        private readonly GlobalProcurementDbContext _GlobalProcurementDbContext;

        public WriteRepository(GlobalProcurementDbContext GlobalProcurementDbContext)
        {
            _GlobalProcurementDbContext = GlobalProcurementDbContext;
        }

        private DbSet<T> Table { get => _GlobalProcurementDbContext.Set<T>(); }
        public async Task AddAsync(T entity)
        {
            await Table.AddAsync(entity);
        }

        public async Task HardDeleteAsync(T entity)
        {
            await Task.Run(() => Table.Remove(entity));

        }
        public async Task SoftDeleteAsync(T entity)
        {
            // Stub nesneyi attach et
            Table.Attach(entity);

            // Sadece IsDeleted alanını güncelle
            var entry = Table.Entry(entity);
            entry.Property("IsDeleted").CurrentValue = true;
            entry.Property("IsDeleted").IsModified = true;

            await Task.CompletedTask;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            await Task.Run(() => Table.Update(entity));
            return entity;
        }

        public async Task<int> CommitAsync()
        {
            return await _GlobalProcurementDbContext.SaveChangesAsync();
        }
    }
}
