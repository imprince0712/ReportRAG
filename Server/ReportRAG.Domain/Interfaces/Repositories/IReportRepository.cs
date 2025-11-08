using ReportRAG.Domain.Entities;
using ReportRAG.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Interfaces.Repositories
{
    public interface IReportRepository
    {
        Task<Report?> GetByIdAsync(string Id, CancellationToken cancellationToken = default);
        Task<List<Report>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<Report>> GetByTypeAsync(ReportType type, CancellationToken cancellationToken = default);
        Task<List<Report>> GetByStatusAsync(ProcessingStatus status, CancellationToken cancellationToken = default);
        Task<List<Report>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
        Task<Report> AddAsync(Report report, CancellationToken cancellationToken = default);
        Task<Report> UpdateAsync(Report report, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
        Task<int> GetCountAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default);
    }
}
