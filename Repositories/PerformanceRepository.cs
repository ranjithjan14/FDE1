using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace FDE1
{
    public class PerformanceRepository : IPerformanceRepository
    {
        private readonly List<PerformanceResult> _store = new List<PerformanceResult>();

        public Task SaveAsync(PerformanceResult result)
        {
            _store.Add(result);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<PerformanceResult>> ListAsync()
        {
            return Task.FromResult((IReadOnlyList<PerformanceResult>)_store.ToList());
        }

    }
}