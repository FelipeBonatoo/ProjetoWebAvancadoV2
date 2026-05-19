using System.Text.Json.Serialization;
using FutebolApi.Models.Enums;

namespace FutebolApi.Models;

public class Time
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public int AnoFundacao { get; set; }
    public Campeonatos Campeonato { get; set; }

    [JsonIgnore]
    public List<Jogador> Jogadores { get; set; } = new List<Jogador>();
}