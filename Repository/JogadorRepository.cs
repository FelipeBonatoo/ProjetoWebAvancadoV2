using FutebolApi.Data;
using FutebolApi.Models;
using FutebolApi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FutebolApi.Repository;

public class JogadorRepository : IJogadorRepository
{
    private readonly AppDbContext _context;

    public JogadorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Jogador>> GetAllAsync()
    {
        return await _context.Jogadores.ToListAsync();
    }

    public async Task<Jogador?> GetByIdAsync(int id)
    {
        return await _context.Jogadores.FindAsync(id);
    }

    public async Task<List<Jogador>> GetByTimeIdAsync(int timeId)
    {
        return await _context.Jogadores
            .Where(j => j.TimeId == timeId)
            .ToListAsync();
    }

    public async Task AddAsync(Jogador jogador)
    {
        _context.Jogadores.Add(jogador);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Jogador jogador)
    {
        _context.Entry(jogador).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var jogador = await _context.Jogadores.FindAsync(id);
        if (jogador != null)
        {
            _context.Jogadores.Remove(jogador);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Jogadores.AnyAsync(j => j.Id == id);
    }

    public async Task<bool> TimeExistsAsync(int timeId)
    {
        return await _context.Times.AnyAsync(t => t.Id == timeId);
    }

    public async Task<int> ContarJogadoresPorTimeAsync(int timeId)
    {
        return await _context.Jogadores
            .CountAsync(j => j.TimeId == timeId);
    }
}
