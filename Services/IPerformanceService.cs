using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FDE1
{
    public interface IPerformanceService
    {
        Task<PerformanceResponseDto> ProcessDailyReturnAsync(PerformanceRequestDto request);
    }
}
