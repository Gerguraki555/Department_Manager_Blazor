using Core.Exceptions;
using Data.Context.Interfaces;
using Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Data.Context
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IdentityUserDbContext _dbContext;

        public UnitOfWork(IdentityUserDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw DepartmentManagerException.DbException(ex);
            }
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
