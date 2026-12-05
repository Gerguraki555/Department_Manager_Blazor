using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Context.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task SaveChangesAsync();
    }
}
