using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTodoList.Data.Location;

/// <summary>
/// Відділення / поштомат Нової Пошти. Джерело — Address.getWarehouses (~56 тис., посторінково).
/// </summary>
[Table("tblWarehouses")]
[Index(nameof(Ref), IsUnique = true)]
// Типовий запит: відділення/поштомати населеного пункту, впорядковані за номером
[Index(nameof(SettlementId), nameof(Category), nameof(Number))]
public class WarehouseEntity
{
    [Key]
    public long Id { get; set; }

    /// <summary>Ref у Новій Пошті.</summary>
    public Guid Ref { get; set; }

    /// <summary>Повна назва, напр. "Відділення №1: вул. ..." (Description).</summary>
    [Required, MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Коротка адреса, напр. "Вінниця, Келецька, 57" (ShortAddress).</summary>
    [Required, MaxLength(300)]
    public string ShortAddress { get; set; } = string.Empty;

    /// <summary>Номер відділення в населеному пункті (Number).</summary>
    public int Number { get; set; }

    /// <summary>
    /// Категорія. Рядковий тип колонки — EF автоматично зберігає enum рядком
    /// ("Branch", "Postomat"...), так само, як в API Нової Пошти.
    /// </summary>
    [Column(TypeName = "varchar(20)")]
    public WarehouseCategory Category { get; set; }

    /// <summary>Максимальна вага відправлення, кг (TotalMaxWeightAllowed; 0 — без обмеження).</summary>
    public int MaxWeightAllowed { get; set; }

    [MaxLength(10)]
    public string? PostalCode { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [ForeignKey(nameof(Settlement))]
    public long SettlementId { get; set; }

    /// <summary>Обов'язковий зв'язок — при видаленні населеного пункту видаляються його відділення (cascade).</summary>
    public SettlementEntity Settlement { get; set; } = null!;
}
