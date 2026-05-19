using FutebolApi.Data;
using FutebolApi.Models;
using FutebolApi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FutebolApi.Repository;

public class TimeRepository : ITimeRepository
{
    private readonly AppDbContext _context;

    public TimeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Time>> GetAllAsync()
    {
        return await _context.Times.ToListAsync();
    }

    public async Task<Time?> GetByIdAsync(int id)
    {
        return await _context.Times.FindAsync(id);
    }

    public async Task AddAsync(Time time)
    {
        _context.Times.Add(time);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Time time)
    {
        _context.Entry(time).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var time = await _context.Times.FindAsync(id);
        if (time != null)
        {
            _context.Times.Remove(time);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Times.AnyAsync(t => t.Id == id);
    }
}
