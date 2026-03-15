using CarApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApp.Application.Interfaces.Services
{
    public interface ICommissionService
    {
        Task<IEnumerable<CommissionReportDto>> GetReportAsync();
    }
}
