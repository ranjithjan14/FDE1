using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FDE1
{
    public interface IPerformanceRepository
    {
        Task SaveAsync(PerformanceResult result);
        Task<IReadOnlyList<PerformanceResult>> ListAsync();
    }
}
