using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTodoList.Data.Location;

[Table("tblSettlements")]
[Index(nameof(Ref), IsUnique = true)]
public class SettlementEntity
{
    [Key]
    public long Id { get; set; }

    /// <summary>Ref у Новій Пошті (на нього посилається SettlementRef відділення).</summary>
    public Guid Ref { get; set; }

    /// <summary>Назва, напр. "Агрономічне" (Description).</summary>
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Тип: місто, село, селище... (SettlementTypeDescription).</summary>
    [Required, MaxLength(50)]
    public string SettlementType { get; set; } = string.Empty;

    /// <summary>Є відділення/поштомати Нової Пошти (Warehouse = "1").</summary>
    public bool HasWarehouses { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [ForeignKey(nameof(Area))]
    public long AreaId { get; set; }

    /// <summary>Обов'язковий зв'язок — при видаленні області видаляються її населені пункти (cascade).</summary>
    public AreaEntity Area { get; set; } = null!;

    /// <summary>
    /// Район. Null для міст обласного значення (Київ, Вінниця тощо) — у Новій Пошті
    /// в них порожній Region, і вони належать напряму області.
    /// </summary>
    [ForeignKey(nameof(District))]
    public long? DistrictId { get; set; }

    /// <summary>При видаленні району населений пункт лишається, DistrictId стає NULL.</summary>
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public DistrictEntity? District { get; set; }

    public ICollection<WarehouseEntity> Warehouses { get; set; } = [];
}
