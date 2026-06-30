using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FDE1
{
    public class PerformanceRequestDto
    {
        public string PortfolioId { get; set; }
        public DateTime ValuationDate { get; set; }
        public decimal? BeginMarketValue { get; set; }    // StartValue
        public decimal? EndMarketValue { get; set; }      // EndValue
        public decimal? NetCashFlow { get; set; }
        public decimal? BenchmarkReturnPCT { get; set; }  // direct benchmark return (%)
        public decimal? BenchmarkStartValue { get; set; } // benchmark start
        public decimal? BenchmarkEndValue { get; set; }   // benchmark end
        public string Currency { get; set; }
        public string RequestedBy { get; set; }
    }
}