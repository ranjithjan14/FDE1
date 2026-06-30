using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace FDE1
{
    public class PerformanceService : IPerformanceService
    {
        private readonly IPerformanceRepository _repository;

        public PerformanceService(IPerformanceRepository repository)
        {
            _repository = repository;
        }

        public async Task<PerformanceResponseDto> ProcessDailyReturnAsync(PerformanceRequestDto request)
        {
            var response = new PerformanceResponseDto
            {
                PortfolioId = request?.PortfolioId ?? string.Empty,
                ValuationDate = request?.ValuationDate ?? default,
                ProcessedAt = DateTime.UtcNow
            };

            var reasons = new List<string>();

            // Mandatory checks
            if (string.IsNullOrWhiteSpace(request?.PortfolioId))
                reasons.Add("PortfolioId is empty.");
            if (request == null || request.ValuationDate == default(DateTime))
                reasons.Add("ValuationDate is not provided.");
            if (!request.BeginMarketValue.HasValue)
                reasons.Add("BeginMarketValue is required.");
            if (!request.EndMarketValue.HasValue)
                reasons.Add("EndMarketValue is required.");
            if (!request.NetCashFlow.HasValue)
                reasons.Add("NetCashFlow is required.");

            var benchmarkProvided = request?.BenchmarkReturnPCT.HasValue ?? false;
            if (!benchmarkProvided)
            {
                if (!request?.BenchmarkStartValue.HasValue ?? true)
                    reasons.Add("BenchmarkStartValue is required if BenchmarkReturnPCT not provided.");
                if (!request?.BenchmarkEndValue.HasValue ?? true)
                    reasons.Add("BenchmarkEndValue is required if BenchmarkReturnPCT not provided.");
            }

            // numeric validations if present
            var startValue = request?.BeginMarketValue ?? 0m;
            var endValue = request?.EndMarketValue ?? 0m;

            if (startValue <= 0m)
                reasons.Add("BeginMarketValue (StartValue) must be > 0.");
            if (request?.BenchmarkStartValue.HasValue == true && request.BenchmarkStartValue.Value <= 0m)
                reasons.Add("BenchmarkStartValue must be > 0.");
            if (endValue < 0m)
                reasons.Add("EndMarketValue must be >= 0.");
            if (request?.BenchmarkEndValue.HasValue == true && request.BenchmarkEndValue.Value < 0m)
                reasons.Add("BenchmarkEndValue must be >= 0.");

            if (reasons.Count > 0)
            {
                response.Status = "INVALID_INPUT";
                response.Reasons = reasons;
                response.ProcessedAt = DateTime.UtcNow;
                return response;
            }

            // Calculations
            var portfolioReturnPct = PerformanceCalculator.CalculatePortfolioReturnPct(startValue, endValue, request.NetCashFlow.GetValueOrDefault());
            decimal benchmarkReturnPct;
            if (benchmarkProvided)
            {
                benchmarkReturnPct = request.BenchmarkReturnPCT.Value;
            }
            else
            {
                benchmarkReturnPct = PerformanceCalculator.CalculateBenchmarkReturnPct(request.BenchmarkStartValue.Value, request.BenchmarkEndValue.Value);
            }

            var excessReturnPct = PerformanceCalculator.CalculateExcessReturnPct(portfolioReturnPct, benchmarkReturnPct);

            var status = Math.Abs(excessReturnPct) <= 2m ? "VALID" : "REVIEW_REQUIRED";

            response.PortfolioReturnPCT = Math.Round(portfolioReturnPct, 6);
            response.BenchmarkReturnPCT = Math.Round(benchmarkReturnPct, 6);
            response.ExcessReturnPCT = Math.Round(excessReturnPct, 6);
            response.Status = status;
            response.Reasons = new List<string>();
            response.ProcessedAt = DateTime.UtcNow;

            // Persist (demo)
            var domain = new PerformanceResult
            {
                PortfolioId = response.PortfolioId,
                ValuationDate = response.ValuationDate,
                PortfolioReturnPCT = response.PortfolioReturnPCT,
                BenchmarkReturnPCT = response.BenchmarkReturnPCT,
                ExcessReturnPCT = response.ExcessReturnPCT,
                Status = response.Status,
                Reasons = response.Reasons,
                ProcessedAt = response.ProcessedAt
            };
            await _repository.SaveAsync(domain);

            return response;
        }
    }
}