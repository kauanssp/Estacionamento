using System.Linq.Expressions;
using EstacionamentoDomain.Base;
using FluentValidation;

namespace EstacionamentoService.Base
{
    public interface IBaseService<TypeEntity> where TypeEntity : IBaseEntity
    {
        TypeOutputModel Create<TypeInputModel,TypeOutputModel,TypeValidator>(TypeEntity entity)
            where TypeInputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>;

        TypeOutputModel ReadById<TypeOutputModel>(int id)
            where TypeOutputModel : class;

        IEnumerable<TypeOutputModel> ReadAll<TypeOutputModel>()
            where TypeOutputModel : class;

        TypeOutputModel Update<TypeInputModel, TypeOutputModel, TypeValidator>(TypeEntity entity)
            where TypeInputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>;

        IEnumerable<TypeOutputModel> ReadAll<TypeOutputModel>(Expression<Func<TypeEntity, bool>> filtro)
            where TypeOutputModel : class;

        void Delete(int id);
    }
}
