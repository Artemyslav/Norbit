using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace WorkoutTracker.Api.Services;

public static class IdHelper
{
    /// <summary>
    /// Находит минимальный свободный ID в таблице.
    /// </summary>
    public static async Task<int> GetNextId<T>(DbSet<T> set, Expression<Func<T, int>> idSelector) where T : class
    {
        var allIds = await set.Select(idSelector).ToListAsync();
        int nextId = 1;
        while (allIds.Contains(nextId))
        {
            nextId++;
        }
        return nextId;
    }
}