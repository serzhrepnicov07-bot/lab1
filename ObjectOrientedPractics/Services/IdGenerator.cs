using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services;

/// <summary>
/// Генерирует уникальные идентификаторы.
/// </summary>
public static class IdGenerator
{
    /// <summary>
    /// Следующий свободный id.
    /// </summary>
    private static int _id = 1;

    /// <summary>
    /// Возвращает следующий id.
    /// </summary>
    /// <returns>Уникальный id.</returns>
    public static int GetNextId()
    {
        return _id++;
    }
}
    


