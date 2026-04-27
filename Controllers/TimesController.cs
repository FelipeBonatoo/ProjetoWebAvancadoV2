using FutebolApi.Models;
using FutebolApi.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FutebolApi.Controllers;

[ApiController]
[Route("api/times")]
public class TimesController : ControllerBase
{
    private readonly ITimeRepository _timeRepository;
    private readonly IJogadorRepository _jogadorRepository;

    public TimesController(ITimeRepository timeRepository, IJogadorRepository jogadorRepository)
    {
        _timeRepository = timeRepository;
        _jogadorRepository = jogadorRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Time>>> GetAll()
    {
        var times = await _timeRepository.GetAllAsync();
        return Ok(times);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Time>> GetById(int id)
    {
        var time = await _timeRepository.GetByIdAsync(id);

        if (time == null)
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        return Ok(time);
    }

    [HttpGet("{id}/jogadores")]
    public async Task<ActionResult<List<Jogador>>> GetJogadores(int id)
    {
        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        var jogadores = await _jogadorRepository.GetByTimeIdAsync(id);
        return Ok(jogadores);
    }

    [HttpGet("{id}/status")]
    public async Task<ActionResult<object>> GetStatus(int id)
    {
        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        var numJogadores = await _jogadorRepository.ContarJogadoresPorTimeAsync(id);
        var status = numJogadores == 11 ? "Completo" : "Incompleto";

        return Ok(new
        {
            TimeId = id,
            NumeroJogadores = numJogadores,
            Status = status
        });
    }

    [HttpPost]
    public async Task<ActionResult<Time>> Create([FromBody] Time time)
    {
        time.Jogadores = new List<Jogador>();

        await _timeRepository.AddAsync(time);
        return CreatedAtAction(nameof(GetById), new { id = time.Id }, time);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Time time)
    {
        if (id != time.Id)
            return BadRequest(new { mensagem = "O ID da URL não corresponde ao ID do body." });

        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        await _timeRepository.UpdateAsync(time);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        await _timeRepository.DeleteAsync(id);
        return NoContent();
    }
}
