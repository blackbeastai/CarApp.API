using CarApp.Application.DTOs;
using CarApp.Application.Interfaces.Repositories;
using CarApp.Application.Interfaces.Services;
using CarApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApp.Application.Services
{
    public class CommissionService : ICommissionService
    {
        private readonly ICommissionRepository _repo;

        public CommissionService(ICommissionRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<CommissionReportDto>> GetReportAsync()
        {
            var salesmen = await _repo.GetAllSalesmenAsync();
            var configs = await _repo.GetCommissionConfigsAsync();
            var reports = new List<CommissionReportDto>();

            foreach (var salesman in salesmen)
            {
                var sales = await _repo.GetSalesRecordsAsync(salesman.Id);
                reports.Add(CalculateRecordsAsync(salesman, sales, configs));
            }
            return reports;
        }

        private static CommissionReportDto CalculateRecordsAsync(Salesman salesman, IEnumerable<SalesRecord> sales, IEnumerable<CommissionConfig> configs)
        {
            decimal totalSalesAmount = 0;
            decimal totalFixed = 0;
            decimal totalClassComm = 0;
            var lines = new List<CommissionLineDto>();
            foreach (var sale in sales)
            {
                var config = configs.FirstOrDefault(c => c.BrandId == sale.BrandId && c.ClassId == sale.ClassId);
                if (config is null) continue;
                decimal saleAmount = sale.ModelPrice * sale.UnitsSold;
                totalSalesAmount += saleAmount;

                // ── Rule 1 ────────────────────────────────
                // Fixed amount per unit sold
                // Only triggers if price > threshold
                // e.g Audi $800 fixed only if price > $25,000
                decimal fixedComm = 0;
                if (sale.ModelPrice > config.PriceThreshold)
                    fixedComm = config.FixedAmount * sale.UnitsSold;

                // ── Rule 2 ────────────────────────────────
                // Class % on total sale amount
                // e.g Audi Class A = 8% of (price × units)
                decimal classComm = saleAmount * config.ClassPercent;

                totalFixed += fixedComm;
                totalClassComm += classComm;

                lines.Add(new CommissionLineDto
                {
                    BrandName = sale.BrandName ?? string.Empty,
                    ClassName = sale.ClassName ?? string.Empty,
                    UnitsSold = sale.UnitsSold,
                    ModelPrice = sale.ModelPrice,
                    FixedCommission = fixedComm,
                    ClassCommission = classComm,
                    LineTotal = fixedComm + classComm
                });
            }
            // ── Rule 3 ────────────────────────────────────
            // Bonus 2% on Class A sales total
            // Qualification: last year sales > $500,000

            decimal bonusComm = 0;

            if (salesman.LastYearSales > 500000)
            {
                decimal classASalesTotal = sales
                    .Where(s => s.ClassId == 1)
                    .Sum(s => s.ModelPrice * s.UnitsSold);

                bonusComm = classASalesTotal * 0.02m;
            }

            return new CommissionReportDto
            {
                SalesmanName = salesman.Name,
                TotalSalesAmount = totalSalesAmount,
                FixedCommission = totalFixed,
                ClassCommission = totalClassComm,
                BonusCommission = bonusComm,
                TotalCommission = totalFixed +
                                   totalClassComm +
                                   bonusComm,
                Lines = lines
            };
        }
    }
}
