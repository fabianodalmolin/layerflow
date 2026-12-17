using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Impressora
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public Tecnologia Tecnologia { get; set; }
    public StatusImpressora Status { get; set; } = StatusImpressora.Disponivel;
    public bool Ativa { get; set; } = true;

        public ICollection<OrdemProducao> OrdensProducao { get; set; } = new List<OrdemProducao>();


    public bool EhCompativelCom(TipoMaterial tipoMaterial)
    {
        return tipoMaterial == TipoMaterial.Resina
            ? Tecnologia == Tecnologia.SLA
            : Tecnologia == Tecnologia.FDM;
    }

    public void AlterarStatusManual(StatusImpressora novoStatus)
    {
        if (Status == StatusImpressora.Imprimindo && novoStatus == StatusImpressora.Manutencao)
            throw new InvalidOperationException("Não é possível colocar em manutenção uma impressora que está imprimindo.");

        if (novoStatus == StatusImpressora.Imprimindo)
            throw new InvalidOperationException("O status Imprimindo só pode ser atribuído ao iniciar uma ordem de produção.");

        Status = novoStatus;
    }
}
