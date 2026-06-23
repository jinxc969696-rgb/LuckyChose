using Microsoft.EntityFrameworkCore;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories;

public class VersionRepository : IVersionRepository
{
    private readonly AppDbContext _context;

    public VersionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VersionUpdate>> GetAllAsync()
    {
        return await _context.VersionUpdates
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();
    }

    public async Task<VersionUpdate?> GetLatestAsync(int platform)
    {
        return await _context.VersionUpdates
            .Where(v => (int)v.Platform == platform)
            .OrderByDescending(v => v.VersionCode)
            .FirstOrDefaultAsync();
    }

    public async Task<VersionUpdate?> GetByIdAsync(long id)
    {
        return await _context.VersionUpdates.FindAsync(id);
    }

    public async Task<VersionUpdate> AddAsync(VersionUpdate version)
    {
        _context.VersionUpdates.Add(version);
        await _context.SaveChangesAsync();
        return version;
    }

    public async Task UpdateAsync(VersionUpdate version)
    {
        _context.VersionUpdates.Update(version);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var version = await _context.VersionUpdates.FindAsync(id);
        if (version != null)
        {
            _context.VersionUpdates.Remove(version);
            await _context.SaveChangesAsync();
        }
    }
}
