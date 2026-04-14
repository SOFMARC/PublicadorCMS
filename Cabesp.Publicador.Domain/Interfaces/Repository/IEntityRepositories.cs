using Cabesp.Publicador.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Domain.Interfaces.Repository
{
    public interface IUsuarioRepository : IBaseRepository<Usuario>
    {
        Task<Usuario?> GetByNomeAsync(string nome);
        Task<IEnumerable<Usuario>> GetByNomeContainsAsync(string nome);
    }

    public interface IPedidoRepository : IBaseRepository<Pedido>
    {
        Task<IEnumerable<Pedido>> GetByCriadoPorAsync(int usuarioId);
        Task<IEnumerable<Pedido>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim);
    }

    public interface IReciboRepository : IBaseRepository<Recibo>
    {
        Task<IEnumerable<Recibo>> GetByCriadoPorAsync(int usuarioId);
        Task<IEnumerable<Recibo>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim);
    }

    public interface IParametroSistemaRepository : IBaseRepository<ParametroSistema>
    {
        Task<ParametroSistema?> GetByNomeAsync(string nome);
        Task<string?> GetValorByNomeAsync(string nome);
        Task SetValorAsync(string nome, string valor, int usuarioId);
    }

    public interface ISessaoRepository : IBaseRepository<Sessao>
    {
        Task<IEnumerable<Sessao>> GetByCriadoPorAsync(int usuarioId);
        Task<IEnumerable<Sessao>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim);
    }
}

