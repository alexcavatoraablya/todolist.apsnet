using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTodoList.Data.Location;

[Table("tblDisctricts")]
[Index(nameof(Ref), IsUnique = true)]
public class DistrictEntity
{
    [Key]
    public long Id { get; set; }

    //Ключ, який зберігається на Новій Пошті
    public Guid Ref { get; set; }

    //Назва області
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [ForeignKey(nameof(Area))]
    public long AreaId { get; set; }

    public AreaEntity Area { get; set; } = null!;
    public ICollection<SettlementEntity> Settlements { get; set; } = [];
}
