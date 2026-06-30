using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FDE1
{
    public static class PerformanceCalculator
    {
        // Portfolio Return = ((EndValue - StartValue - NetCashFlow) / StartValue) ×100
        public static decimal CalculatePortfolioReturnPct(decimal startValue, decimal endValue, decimal netCashFlow)
        {
            if (startValue == 0) return 0m;
            var ret = ((endValue - startValue - netCashFlow) / startValue) * 100m;
            return ret;
        }

        // Benchmark Return = ((BenchmarkEndValue - BenchmarkStartValue) / BenchmarkStartValue) ×100
        public static decimal CalculateBenchmarkReturnPct(decimal benchmarkStart, decimal benchmarkEnd)
        {
            if (benchmarkStart == 0) return 0m;
            var ret = ((benchmarkEnd - benchmarkStart) / benchmarkStart) * 100m;
            return ret;
        }

        public static decimal CalculateExcessReturnPct(decimal portfolioReturnPct, decimal benchmarkReturnPct)
        {
            return portfolioReturnPct - benchmarkReturnPct;
        }
    }
}