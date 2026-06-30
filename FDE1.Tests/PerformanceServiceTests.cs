using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FDE1.Tests
{
    [TestFixture]
    public class PerformanceServiceTests
    {
        private IPerformanceRepository _repo;
        private IPerformanceService _service;

        [SetUp]
        public void Setup()
        {
            _repo = new PerformanceRepository();
            _service = new PerformanceService(_repo);
        }

        [Test]
        public async Task ValidInput_ReturnsValidStatus()
        {
            var req = new PerformanceRequestDto
            {
                PortfolioId = "P1",
                ValuationDate = DateTime.UtcNow.Date,
                BeginMarketValue = 1000m,
                EndMarketValue = 1020m,
                NetCashFlow = 0m,
                BenchmarkStartValue = 100m,
                BenchmarkEndValue = 101m
            };

            var res = await _service.ProcessDailyReturnAsync(req);
            
            Assert.AreEqual("VALID", res.Status);
            Assert.IsNotNull(res.PortfolioReturnPCT);
        }

        [Test]
        public async Task ExcessGreaterThan2Percent_ReturnsReviewRequired()
        {
            var req = new PerformanceRequestDto
            {
                PortfolioId = "P2",
                ValuationDate = DateTime.UtcNow.Date,
                BeginMarketValue = 1000m,
                EndMarketValue = 1100m,
                NetCashFlow = 0m,
                BenchmarkStartValue = 100m,
                BenchmarkEndValue = 101m
            };

            var res = await _service.ProcessDailyReturnAsync(req);
            Assert.AreEqual("REVIEW_REQUIRED", res.Status);
            Assert.Greater(Math.Abs(res.ExcessReturnPCT), 2m);
        }

        [Test]
        public async Task InvalidInput_ReturnsInvalidInput()
        {
            var req = new PerformanceRequestDto
            {
                PortfolioId = "",
                ValuationDate = default(DateTime),
                BeginMarketValue = 0m,
                EndMarketValue = 100m,
                NetCashFlow = 0m,
                BenchmarkStartValue = 0m,
                BenchmarkEndValue = 100m
            };

            var res = await _service.ProcessDailyReturnAsync(req);
            Assert.AreEqual("INVALID_INPUT", res.Status);
            Assert.IsNotEmpty(res.Reasons);
        }

    }
}
