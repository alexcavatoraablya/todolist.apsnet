namespace WebTodoList.Data.Location;


/// <summary>
/// Категорія точки Нової Пошти (CategoryOfWarehouse). У БД зберігається рядком.
/// </summary>
public enum WarehouseCategory
{
    /// <summary>Відділення.</summary>
    Branch,
    /// <summary>Поштомат.</summary>
    Postomat,
    /// <summary>Пункт приймання-видачі (в магазині).</summary>
    Store,
    /// <summary>Пункт лише для відправлення.</summary>
    DropOff
}