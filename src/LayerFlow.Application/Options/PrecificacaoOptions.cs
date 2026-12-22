namespace LayerFlow.Application.Options;

public class PrecificacaoOptions
{
    public const string SectionName = "Precificacao";

    public decimal PrecoKwh { get; set; }
    public decimal PotenciaMediaWatts { get; set; }
    public decimal CustoHoraMaquina { get; set; }
    public decimal ValorHoraMaoDeObra { get; set; }
    public decimal TaxaFalha { get; set; }
    public decimal MargemLucro { get; set; }
    public int ValidadeOrcamentoDias { get; set; }
    public string UfOrigem { get; set; } = string.Empty;
}
