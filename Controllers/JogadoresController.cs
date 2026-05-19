using FutebolApi.Models;
using FutebolApi.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FutebolApi.Controllers;

[ApiController]
[Route("api/jogadores")]
public class JogadoresController : ControllerBase
{
    private readonly IJogadorRepository _jogadorRepository;

    public JogadoresController(IJogadorRepository jogadorRepository)
    {
        _jogadorRepository = jogadorRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<object>>> GetAll()
    {
        var jogadores = await _jogadorRepository.GetAllAsync();
        var jogadoresBasicos = jogadores.Select(CriarJogadorBasico);
        return Ok(jogadoresBasicos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var jogador = await _jogadorRepository.GetByIdAsync(id);

        if (jogador == null)
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });

        return Ok(CriarJogadorBasico(jogador));
    }

    [HttpPost]
    public async Task<ActionResult<Jogador>> Create([FromBody] Jogador jogador)
    {
        if (jogador.Idade < 16)
            return BadRequest(new { mensagem = "O jogador deve ter pelo menos 16 anos." });

        if (!await _jogadorRepository.TimeExistsAsync(jogador.TimeId))
            return BadRequest(new { mensagem = $"Time com ID {jogador.TimeId} não existe." });

        var total = await _jogadorRepository.ContarJogadoresPorTimeAsync(jogador.TimeId);
        if (total >= 11)
            return BadRequest(new { mensagem = "O time já tem 11 jogadores. Não é possível adicionar mais." });

        await _jogadorRepository.AddAsync(jogador);
        return CreatedAtAction(nameof(GetById), new { id = jogador.Id }, jogador);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Jogador jogador)
    {
        if (id != jogador.Id)
            return BadRequest(new { mensagem = "O ID da URL não corresponde ao ID do body." });

        if (!await _jogadorRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });
        if (jogador.Idade < 16)
            return BadRequest(new { mensagem = "O jogador deve ter pelo menos 16 anos." });

        if (!await _jogadorRepository.TimeExistsAsync(jogador.TimeId))
            return BadRequest(new { mensagem = $"Time com ID {jogador.TimeId} não existe." });

        await _jogadorRepository.UpdateAsync(jogador);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _jogadorRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });

        await _jogadorRepository.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetStatus(int id)
    {
        var jogador = await _jogadorRepository.GetByIdAsync(id);

        if (jogador == null)
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });

        return Ok(new
        {
            id = jogador.Id,
            nome = jogador.Nome,
            posicao = jogador.Posicao.ToString(),
            idade = jogador.Idade,
            isLesionado = jogador.IsLesionado ? "Sim" : "Não",
            isTitular = jogador.IsTitular ? "Sim" : "Não",
            status = jogador.IsLesionado ? "Indisponível (Lesionado)" : (jogador.IsTitular ? "Disponível (Titular)" : "Disponível (Reserva)")
        });
    }

    private object CriarJogadorBasico(Jogador jogador)
    {
        return new
        {
            jogador.Id,
            jogador.Nome,
            jogador.Posicao,
            jogador.Idade,
            jogador.TimeId
        };
    }

    //testeatt
}
