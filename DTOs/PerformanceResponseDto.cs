using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FDE1
{
    public class PerformanceResponseDto
    {
        public string PortfolioId { get; set; }
        public DateTime ValuationDate { get; set; }
        public decimal PortfolioReturnPCT { get; set; }
        public decimal BenchmarkReturnPCT { get; set; }
        public decimal ExcessReturnPCT { get; set; }
        public string Status { get; set; } // VALID | REVIEW_REQUIRED | INVALID_INPUT
        public List<string> Reasons { get; set; } = new List<string>();
        public DateTime ProcessedAt { get; set; }
    }
}