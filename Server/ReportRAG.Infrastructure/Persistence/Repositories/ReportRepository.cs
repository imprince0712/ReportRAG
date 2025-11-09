using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ReportRAG.Domain.Entities;
using ReportRAG.Domain.Enums;
using ReportRAG.Domain.Interfaces.Repositories;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ReportRAG.Infrastructure.Persistence.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ConcurrentDictionary<string, Report> _cache = new();
        private readonly string _dataFilePath;
        private readonly SemaphoreSlim _fileLock = new(1, 1);
        private readonly ILogger<ReportRepository> _logger;
        public ReportRepository(IOptions<RAGSettings> settings, ILogger<ReportRepository> logger)
        {            
            _logger = logger;
            var indexDir = settings.Value.IndexDirectory;
            Directory.CreateDirectory(indexDir);
            _dataFilePath = Path.Combine(indexDir, "reports_metadata.json");
            LoadFromFile();
        }

        public async Task<Report> AddAsync(Report report, CancellationToken cancellationToken = default)
        {
            await _fileLock.WaitAsync(cancellationToken);
            try
            {
                if (string.IsNullOrEmpty(report.Id))              
                    report.Id = Guid.NewGuid().ToString();

                report.CreatedAt = DateTime.UtcNow;
                report.UpdatedAt = DateTime.UtcNow;
                _cache[report.Id] = report;
                await SaveToFileAsync(cancellationToken);
                return report;

            }
            finally
            {
                _fileLock.Release();
            }
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            await _fileLock.WaitAsync(cancellationToken);
            try
            {
                if (_cache.TryRemove(id, out _))
                {
                    await SaveToFileAsync(cancellationToken);
                    _logger.LogInformation("Deleted report with ID {Id}", id);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Attempted to delete non-existent report with ID {Id}", id);
                    return false;
                }
            }
            finally
            {
                _fileLock.Release();
            }
            throw new NotImplementedException();
        }

        public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.ContainsKey(id);

        }

        public async Task<List<Report>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.Values.ToList();
        }

        public async Task<List<Report>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.Values.Where(r => r.CreatedAt >= from && r.CreatedAt <= to).ToList();
        }

        public async Task<Report?> GetByIdAsync(string Id, CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.TryGetValue(Id, out var report) ? report : null;
            throw new NotImplementedException();
        }

        public async Task<List<Report>> GetByStatusAsync(ProcessingStatus status, CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.Values.Where(r => r.Status == status).ToList();
        }

        public async Task<List<Report>> GetByTypeAsync(ReportType type, CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.Values.Where(r => r.Type == type).ToList();
        }

        public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            return _cache.Count;
        }

        public async Task<Report> UpdateAsync(Report report, CancellationToken cancellationToken = default)
        {
           await _fileLock.WaitAsync(cancellationToken);
            try
            {
                if(!_cache.ContainsKey(report.Id))
                {
                    throw new KeyNotFoundException($"Report with ID {report.Id} not found.");
                }
                report.UpdatedAt = DateTime.UtcNow;
                _cache[report.Id] = report;
                await SaveToFileAsync(cancellationToken);
                return report;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    var json = File.ReadAllText(_dataFilePath);
                    var reports = JsonSerializer.Deserialize<List<Report>>(json);
                    if (reports != null)
                    {
                        foreach(var report in reports)
                        {
                            _cache[report.Id] = report;
                        }
                        _logger.LogInformation("Loaded {Count} reports from file", reports.Count);
                    }
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error loading reports metadata from file.");
            }
        }

        private async Task SaveToFileAsync(CancellationToken cancellationToken)
        {
            try
            {
                var reports = _cache.Values.ToList();
                var json = JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_dataFilePath, json, cancellationToken);
                _logger.LogInformation("Saved {Count} reports to file", reports.Count);

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error saving reports to file");
                throw;
            }
        }

    }

    public class RAGSettings
    {
        public string ReportsDirectory { get; set; } = "./Reports";
        public string IndexDirectory { get; set; } = "./Index";
        public int ChunkSize { get; set; } = 1000;
        public int ChunkOverlap { get; set; } = 200;
        public string[] SupportedExtensions { get; set; } = { ".txt", ".pdf", ".docx", ".md" };
    }
}
