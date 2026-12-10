using EstacionamentoDomain;
using EstacionamentoRepository.Context;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EstacionamentoService.Servicos
{
    public class EstadiaService
    {
        private readonly MyDBContext _contexto;
        private readonly IBaseService<Estadia> _servico;

        public EstadiaService(MyDBContext contexto, IBaseService<Estadia> servico)
        {
            _contexto = contexto;
            _servico = servico;
        }

        public List<Veiculo> Veiculos(int? veiculoAtual)
        {
            return _contexto.Veiculo.AsNoTracking()
                .Include(veiculo => veiculo.TipoVeiculo)
                .Where(veiculo => veiculo.Id == veiculoAtual || !_contexto.Estadia.Any(estadia =>
                    estadia.Veiculo.Id == veiculo.Id && estadia.DataHoraSaida == null))
                .OrderBy(veiculo => veiculo.Placa).ToList();
        }

        public Estadia Buscar(int id)
        {
            return _contexto.Estadia.AsNoTracking().Include(x => x.Veiculo).ThenInclude(x => x.TipoVeiculo)
                .Include(x => x.Funcionario).Single(x => x.Id == id);
        }

        public Estadia Salvar(int? id, int veiculoId, int funcionarioId, DateTime entrada, bool encerrada, string observacao)
        {
            try
            {
                var veiculo = _contexto.Veiculo.Find(veiculoId);
                var funcionario = _contexto.Funcionario.Find(funcionarioId);
                if (veiculo is null || funcionario is null)
                    throw new InvalidOperationException("O veículo ou funcionário não está mais cadastrado.");

                var estadia = id.HasValue
                    ? _contexto.Estadia.Find(id.Value) ?? throw new InvalidOperationException("Estadia não encontrada.")
                    : new Estadia();

                if (estadia.DataHoraSaida.HasValue != encerrada)
                    throw new InvalidOperationException("A situação da estadia mudou. Abra o registro novamente.");

                estadia.Funcionario = funcionario;
                estadia.Observacao = observacao;
                if (encerrada)
                    return _servico.Update<Estadia, Estadia, EstadiaEdicaoValidator>(estadia);

                if (id.HasValue && _contexto.Estadia.Any(x => x.Id != estadia.Id
                    && x.Veiculo.Id == veiculoId && x.DataHoraSaida > entrada))
                    throw new InvalidOperationException("A entrada não pode ficar antes da saída de outra estadia do veículo.");

                estadia.Veiculo = veiculo;
                estadia.DataHoraEntrada = entrada;
                if (id.HasValue)
                    return _servico.Update<Estadia, Estadia, EstadiaValidator>(estadia);

                return _servico.Create<Estadia, Estadia, EstadiaValidator>(estadia);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Estadia_VeiculoId" })
            {
                throw new InvalidOperationException("Este veículo já tem uma estadia em aberto.", ex);
            }
            finally
            {
                _contexto.ChangeTracker.Clear();
            }
        }

        public List<Estadia> EmAberto()
        {
            return _contexto.Estadia.AsNoTracking()
                .Where(estadia => estadia.DataHoraSaida == null && !estadia.Pagamentos.Any())
                .Include(estadia => estadia.Veiculo).ThenInclude(veiculo => veiculo.TipoVeiculo)
                .OrderBy(estadia => estadia.DataHoraEntrada).ToList();
        }

        public Estadia Pagar(int id, DateTime saida, string? forma)
        {
            try
            {
                var estadia = _contexto.Estadia
                    .Include(x => x.Veiculo).ThenInclude(x => x.TipoVeiculo)
                    .Include(x => x.Funcionario).Include(x => x.Pagamentos)
                    .SingleOrDefault(x => x.Id == id);

                if (estadia is null || estadia.DataHoraSaida.HasValue || estadia.Pagamentos.Count > 0)
                    throw new InvalidOperationException("Essa estadia não está disponível para pagamento.");

                var total = EstadiaValidator.CalcularTotal(saida - estadia.DataHoraEntrada, estadia.Veiculo.TipoVeiculo);
                if (total > 0 && forma is null)
                    throw new InvalidOperationException("Selecione a forma de pagamento.");

                estadia.DataHoraSaida = saida;
                estadia.ValorTotal = total;
                if (total > 0)
                {
                    estadia.Pagamentos.Add(new Pagamento
                    {
                        Estadia = estadia,
                        FormaPagamento = forma!,
                        Valor = total,
                        DataPagamento = saida
                    });
                }

                return _servico.Update<Estadia, Estadia, EstadiaValidator>(estadia);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new InvalidOperationException("A estadia já foi alterada. Clique em Novo para atualizar a lista.", ex);
            }
            finally
            {
                _contexto.ChangeTracker.Clear();
            }
        }

        public void ExcluirPagamento(int id)
        {
            try
            {
                var estadia = _contexto.Estadia.Include(x => x.Veiculo).Include(x => x.Funcionario)
                    .Include(x => x.Pagamentos).SingleOrDefault(x => x.Id == id);
                if (estadia is null || estadia.DataHoraSaida is null || estadia.Pagamentos.Count == 0)
                    throw new InvalidOperationException("Pagamento não encontrado.");
                if (_contexto.Estadia.Any(x => x.Veiculo.Id == estadia.Veiculo.Id && x.Id > estadia.Id))
                    throw new InvalidOperationException("Este veículo já tem uma estadia posterior.");

                _contexto.Pagamento.RemoveRange(estadia.Pagamentos);
                estadia.Pagamentos.Clear();
                estadia.DataHoraSaida = null;
                estadia.ValorTotal = 0;
                _servico.Update<Estadia, Estadia, EstadiaValidator>(estadia);
            }
            finally
            {
                _contexto.ChangeTracker.Clear();
            }
        }
    }
}
