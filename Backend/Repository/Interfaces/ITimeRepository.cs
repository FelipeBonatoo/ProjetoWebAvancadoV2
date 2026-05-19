using FutebolApi.Models;

namespace FutebolApi.Repository.Interfaces;

public interface ITimeRepository
{
    Task<List<Time>> GetAllAsync();           // Buscar todos os times
    Task<Time?> GetByIdAsync(int id);        // Buscar um time pelo ID
    Task AddAsync(Time time);                 // Criar um novo time
    Task UpdateAsync(Time time);              // Atualizar um time existente
    Task DeleteAsync(int id);                 // Deletar um time pelo ID
    Task<bool> ExistsAsync(int id);           // Verificar se um time existe
}
