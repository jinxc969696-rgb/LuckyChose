using Microsoft.EntityFrameworkCore;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories;

public class PredictionRepository : IPredictionRepository
{
    private readonly AppDbContext _context;

    public PredictionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Prediction> AddAsync(Prediction prediction)
    {
        _context.Predictions.Add(prediction);
        await _context.SaveChangesAsync();
        return prediction;
    }

    public async Task<List<Prediction>> GetByUserAsync(long userId, int page, int size)
    {
        return await _context.Predictions
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<int> GetCountByUserAsync(long userId)
    {
        return await _context.Predictions
            .Where(p => p.UserId == userId)
            .CountAsync();
    }

    public async Task<Prediction?> GetByIdAsync(long id)
    {
        return await _context.Predictions.FindAsync(id);
    }

    public async Task DeleteAsync(long id)
    {
        var prediction = await _context.Predictions.FindAsync(id);
        if (prediction != null)
        {
            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Predictions.CountAsync();
    }

    public async Task<int> GetTodayCountAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Predictions
            .Where(p => p.CreatedAt >= today)
            .CountAsync();
    }

    public async Task<int> GetTodayCountByUserAsync(long userId)
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Predictions
            .Where(p => p.UserId == userId && p.CreatedAt >= today)
            .CountAsync();
    }

    public async Task<List<Prediction>> GetAllAsync(int page, int size)
    {
        return await _context.Predictions
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }
}
