using EstacionamentoDomain.Base;

namespace EstacionamentoRepository.Base
{
    public interface IBaseRepository<TypeEntity> where TypeEntity : IBaseEntity
    {
        // Métodos do CRUD
        void Create(TypeEntity entity);
        TypeEntity? ReadById(int id);
        IList<TypeEntity> ReadAll();
        IQueryable<TypeEntity> Consultar();
        void Update(TypeEntity entity);
        void Delete(int id);
    }
}
