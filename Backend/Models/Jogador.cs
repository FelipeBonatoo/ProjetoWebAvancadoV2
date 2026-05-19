using FutebolApi.Models.Enums;
using System.Text.Json.Serialization;

namespace FutebolApi.Models;

public class Jogador
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public Posicao Posicao { get; set; }
    public int Idade { get; set; }
    public int TimeId { get; set; }
    public bool IsLesionado { get; set; } = false;
    public bool IsTitular { get; set; } = false;

    [JsonIgnore]
    public Time? Time { get; set; }
}