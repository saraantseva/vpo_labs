using Blogers.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Blogers.Domain.Abstractions
{
    public interface IRepository<T>
        where T : Entity
    {
        Task<T?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[]? includesProperties);

        Task<IReadOnlyList<T>> ListAllAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Получение отфильтрованного списка
        /// </summary>
        /// <param name="filter">Делегат-условие отбора</param>
        /// <param name="cancellationToken"></param>
        /// <param name="includesProperties">Делегаты для подключения навигационных свойств</param>
        /// <returns></returns>
        Task<IReadOnlyList<T>> ListAsync(
         Expression<Func<T, bool>> filter,
         CancellationToken cancellationToken = default,
         params Expression<Func<T, object>>[]? includesProperties);

        Task AddAsync(
            T entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Изменение сущности
        /// </summary>
        /// <param name="entity">Сущность с измененным содержимым</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task UpdateAsync(
            T entity,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            T entity,
            CancellationToken cancellationToken = default);

        Task<T?> FirstOrDefaultAsync(
         Expression<Func<T, bool>> filter,
         CancellationToken cancellationToken = default);
    }
}
