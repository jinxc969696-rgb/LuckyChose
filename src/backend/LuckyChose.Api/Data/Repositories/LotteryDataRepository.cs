using Microsoft.EntityFrameworkCore;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories;

public class LotteryDataRepository : ILotteryDataRepository
{
    private readonly AppDbContext _context;

    public LotteryDataRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LotteryDatum>> GetHistoryAsync(int lotteryType, int page, int size)
    {
        return await _context.LotteryData
            .Where(d => (int)d.LotteryType == lotteryType)
            .OrderByDescending(d => d.DrawDate)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<int> GetHistoryCountAsync(int lotteryType)
    {
        return await _context.LotteryData
            .Where(d => (int)d.LotteryType == lotteryType)
            .CountAsync();
    }

    public async Task<LotteryDatum?> GetLatestAsync(int lotteryType)
    {
        return await _context.LotteryData
            .Where(d => (int)d.LotteryType == lotteryType)
            .OrderByDescending(d => d.DrawDate)
            .FirstOrDefaultAsync();
    }

    public async Task<LotteryDatum?> GetByPeriodAsync(int lotteryType, string period)
    {
        return await _context.LotteryData
            .FirstOrDefaultAsync(d => (int)d.LotteryType == lotteryType && d.Period == period);
    }

    public async Task<List<LotteryDatum>> GetRecentAsync(int lotteryType, int count)
    {
        return await _context.LotteryData
            .Where(d => (int)d.LotteryType == lotteryType)
            .OrderByDescending(d => d.DrawDate)
            .Take(count)
            .OrderBy(d => d.DrawDate)
            .ToListAsync();
    }

    public async Task<LotteryDatum> AddAsync(LotteryDatum data)
    {
        _context.LotteryData.Add(data);
        await _context.SaveChangesAsync();
        return data;
    }

    public async Task UpdateAsync(LotteryDatum data)
    {
        _context.LotteryData.Update(data);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var data = await _context.LotteryData.FindAsync(id);
        if (data != null)
        {
            _context.LotteryData.Remove(data);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int lotteryType, string period)
    {
        return await _context.LotteryData
            .AnyAsync(d => (int)d.LotteryType == lotteryType && d.Period == period);
    }
}
