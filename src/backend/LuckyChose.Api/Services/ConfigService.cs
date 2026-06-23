using LuckyChose.Api.Data;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LuckyChose.Api.Services;

public class ConfigService : IConfigService
{
    private readonly AppDbContext _context;

    public ConfigService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SystemConfig>> GetAllAsync()
    {
        return await _context.SystemConfigs.OrderBy(c => c.ConfigKey).ToListAsync();
    }

    public async Task UpdateAsync(string key, string value, string? description)
    {
        var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.ConfigKey == key);
        if (config != null)
        {
            config.ConfigValue = value;
            if (description != null) config.Description = description;
        }
        else
        {
            _context.SystemConfigs.Add(new SystemConfig
            {
                ConfigKey = key,
                ConfigValue = value,
                Description = description
            });
        }
        await _context.SaveChangesAsync();
    }

    public async Task<string?> GetValueAsync(string key)
    {
        var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.ConfigKey == key);
        return config?.ConfigValue;
    }
}
