using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTodoList.Data.Location;

[Table("tblAreas")]
[Index(nameof(Ref), IsUnique = true)]
public class AreaEntity
{
    [Key]
    public long Id { get; set; }

    //Ключ, який зберігається на Новій Пошті
    public Guid Ref { get; set; }

    //Назва області
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<DistrictEntity> Districts { get; set; } = [];
    public ICollection<SettlementEntity> Settlements { get; set; } = [];
}
