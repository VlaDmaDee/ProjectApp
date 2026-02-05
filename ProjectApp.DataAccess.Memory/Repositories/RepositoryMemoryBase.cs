// ProjectApp.DataAccess.Memory/Repositories/RepositoryMemoryBase.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public abstract class RepositoryMemoryBase<T> where T : class {
        protected readonly MemoryDbContext _db;
        protected abstract List<T> Entities { get; }

        protected RepositoryMemoryBase(MemoryDbContext db) {
            _db = db;
        }

        public virtual IQueryable<T> Query() => Entities.AsQueryable();

        public virtual T? Get(Guid id) {
            // Zakłada, że encje mają właściwość Id typu Guid
            var prop = typeof(T).GetProperty("Id");
            return Entities.FirstOrDefault(e => (Guid)prop!.GetValue(e)! == id);
        }

        public virtual void Add(T entity) => Entities.Add(entity);
        public virtual void Remove(T entity) => Entities.Remove(entity);
    }
}