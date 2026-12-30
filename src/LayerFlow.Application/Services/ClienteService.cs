using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;
using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Interfaces;

namespace LayerFlow.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;
    private readonly IViaCepClient _viaCepClient;

    public ClienteService(IClienteRepository repository, IViaCepClient viaCepClient)
    {
        _repository = repository;
        _viaCepClient = viaCepClient;
    }

    public async Task<PaginacaoResponse<ClienteResponse>> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        if (pagina < 1) pagina = 1;
        if (tamanhoPagina < 1) tamanhoPagina = 10;
        if (tamanhoPagina > 100) tamanhoPagina = 100;

        var (itens, totalRegistros) = await _repository.ListarPaginadoAsync(
            pagina, tamanhoPagina, cancellationToken);

        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanhoPagina);

        return new PaginacaoResponse<ClienteResponse>(
            itens.Select(MapearParaResponse),
            pagina,
            tamanhoPagina,
            totalRegistros,
            totalPaginas
        );
    }

    public async Task<ClienteResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Cliente com Id {id} não encontrado.");

        return MapearParaResponse(cliente);
    }

    public async Task<ClienteResponse> CriarAsync(
        CriarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var existente = await _repository.ObterPorEmailAsync(emailNormalizado, cancellationToken);
        if (existente is not null)
            throw new InvalidOperationException($"Já existe um cliente cadastrado com o e-mail '{request.Email}'.");

        var endereco = await _viaCepClient.ConsultarCepAsync(request.Cep, cancellationToken);

        var cliente = new Cliente
        {
            Nome = request.Nome.Trim(),
            Email = emailNormalizado,
            Telefone = request.Telefone.Trim(),
            Cep = endereco.Cep,
            Logradouro = string.IsNullOrWhiteSpace(endereco.Logradouro) ? "Não informado" : endereco.Logradouro,
            Numero = request.Numero.Trim(),
            Complemento = string.IsNullOrWhiteSpace(request.Complemento) ? null : request.Complemento.Trim(),
            Bairro = string.IsNullOrWhiteSpace(endereco.Bairro) ? "Não informado" : endereco.Bairro,
            Cidade = endereco.Cidade,
            Uf = endereco.Uf,
            DataCadastro = DateTime.UtcNow
        };

        await _repository.AdicionarAsync(cliente, cancellationToken);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(cliente);
    }

    public async Task<ClienteResponse> AtualizarAsync(
        int id,
        AtualizarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Cliente com Id {id} não encontrado.");

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var existenteComEmail = await _repository.ObterPorEmailAsync(emailNormalizado, cancellationToken);
        if (existenteComEmail is not null && existenteComEmail.Id != id)
            throw new InvalidOperationException($"Já existe outro cliente cadastrado com o e-mail '{request.Email}'.");

        var endereco = await _viaCepClient.ConsultarCepAsync(request.Cep, cancellationToken);

        cliente.Nome = request.Nome.Trim();
        cliente.Email = emailNormalizado;
        cliente.Telefone = request.Telefone.Trim();
        cliente.Cep = endereco.Cep;
        cliente.Logradouro = string.IsNullOrWhiteSpace(endereco.Logradouro) ? "Não informado" : endereco.Logradouro;
        cliente.Numero = request.Numero.Trim();
        cliente.Complemento = string.IsNullOrWhiteSpace(request.Complemento) ? null : request.Complemento.Trim();
        cliente.Bairro = string.IsNullOrWhiteSpace(endereco.Bairro) ? "Não informado" : endereco.Bairro;
        cliente.Cidade = endereco.Cidade;
        cliente.Uf = endereco.Uf;

        _repository.Atualizar(cliente);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(cliente);
    }

    public async Task RemoverAsync(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Cliente com Id {id} não encontrado.");

        var possuiPedidos = await _repository.PossuiPedidosAsync(id, cancellationToken);
        if (possuiPedidos)
            throw new InvalidOperationException("Não é possível remover um cliente que possui pedidos cadastrados.");

        _repository.Remover(cliente);
        await _repository.SalvarAlteracoesAsync(cancellationToken);
    }

    private static ClienteResponse MapearParaResponse(Cliente cliente) => new(
        cliente.Id,
        cliente.Nome,
        cliente.Email,
        cliente.Telefone,
        cliente.Cep,
        cliente.Logradouro,
        cliente.Numero,
        cliente.Complemento,
        cliente.Bairro,
        cliente.Cidade,
        cliente.Uf,
        cliente.DataCadastro
    );
}
