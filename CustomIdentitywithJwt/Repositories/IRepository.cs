using System;
namespace CustomIdentitywithJwt.Repositories
{
	public interface IRepository<TEntity> where TEntity : class
	{
		void Add(TEntity entity);

		void Delete(TEntity entity);

        void Delete(int id);

        void Update(TEntity entity);

        TEntity GetById(int id);

    }
}


