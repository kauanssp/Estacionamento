using EstacionamentoDomain.Base;
using EstacionamentoRepository.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EstacionamentoRepository.Base
{
    public class BaseRepository<TypeEntity> : IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        protected readonly MyDBContext _myDBContext;

        public BaseRepository(MyDBContext myDBContext)
        {
            _myDBContext = myDBContext;
            _myDBContext.Set<TypeEntity>();
        }

        public void Create(TypeEntity entity)
        {
            var pendentes = _myDBContext.ChangeTracker.Entries()
                .Where(entry => entry.State == EntityState.Added)
                .Select(entry => entry.Entity)
                .ToHashSet(ReferenceEqualityComparer.Instance);
            var registro = _myDBContext.Add(entity);
            var chavePrimaria = registro.Metadata.FindPrimaryKey()?.GetName();
            try
            {
                _myDBContext.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                var novasEntradas = _myDBContext.ChangeTracker.Entries()
                    .Where(entry => entry.State == EntityState.Added && !pendentes.Contains(entry.Entity))
                    .ToList();
                foreach (var entry in novasEntradas)
                    entry.State = EntityState.Detached;

                if (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } erro &&
                    erro.ConstraintName == chavePrimaria)
                    throw new InvalidOperationException("Não é possível cadastrar. Já existe um cadastro com esse ID.", ex);

                throw;
            }
        }

        public TypeEntity ReadById(int id)
        {
            var dbContext = _myDBContext.Set<TypeEntity>().AsQueryable();
            return dbContext.FirstOrDefault(x => x.Id == id);
        }

        public IList<TypeEntity> ReadAll()
        {
            var dbContext = _myDBContext.Set<TypeEntity>().AsQueryable();
            return dbContext.ToList();
        }

        public IQueryable<TypeEntity> Consultar()
        {
            return _myDBContext.Set<TypeEntity>().AsNoTracking();
        }

        public void Update(TypeEntity entity)
        {
            var localEntity = _myDBContext.Set<TypeEntity>()
                .Local
                .FirstOrDefault(existingEntity => existingEntity.Id == entity.Id);

            if (localEntity is not null)
            {
                _myDBContext.Entry(localEntity).CurrentValues.SetValues(entity);
                _myDBContext.Entry(localEntity).State = EntityState.Modified;
            }
            else
            {
                _myDBContext.Entry(entity).State = EntityState.Modified;
            }

            try
            {
                _myDBContext.SaveChanges();
            }
            catch (DbUpdateException)
            {
                _myDBContext.ChangeTracker.Clear();
                throw;
            }
        }

        public void Delete(int id)
        {
            var entity = ReadById(id);
            if (entity is null)
                throw new KeyNotFoundException($"Cadastro com ID {id} não encontrado.");

            var registro = _myDBContext.Remove(entity);
            try
            {
                _myDBContext.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                registro.State = EntityState.Unchanged;
                if (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation } erro)
                {
                    var mensagem = erro.ConstraintName switch
                    {
                        "FK_Veiculo_TipoVeiculo_TipoVeiculoId" => "Este tipo está em uso. Altere o tipo dos veículos vinculados antes de excluí-lo.",
                        "FK_Estadia_Veiculo_VeiculoId" => "Este veículo tem estadias registradas e não pode ser excluído.",
                        _ => "Este cadastro está vinculado a outros registros e não pode ser excluído."
                    };
                    throw new InvalidOperationException(mensagem, ex);
                }

                throw;
            }
        }
    }
}
