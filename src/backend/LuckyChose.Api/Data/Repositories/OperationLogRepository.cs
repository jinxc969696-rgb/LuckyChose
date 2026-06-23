using Microsoft.EntityFrameworkCore;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories;

public class OperationLogRepository : IOperationLogRepository
{
    private readonly AppDbContext _context;

    public OperationLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OperationLog> AddAsync(OperationLog log)
    {
        _context.OperationLogs.Add(log);
        await _context.SaveChangesAsync();
        return log;
    }

    public async Task<List<OperationLog>> GetAllAsync(int page, int size, string? action = null)
    {
        var query = _context.OperationLogs.AsQueryable();

        if (!string.IsNullOrEmpty(action))
        {
            query = query.Where(l => l.Action == action);
        }

        return await query
            .Include(l => l.Admin)
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync(string? action = null)
    {
        var query = _context.OperationLogs.AsQueryable();

        if (!string.IsNullOrEmpty(action))
        {
            query = query.Where(l => l.Action == action);
        }

        return await query.CountAsync();
    }
}
