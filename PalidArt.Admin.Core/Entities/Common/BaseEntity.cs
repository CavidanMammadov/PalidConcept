using System.ComponentModel.DataAnnotations;

namespace PalidArt.Admin.Core.Entities.Common;

public class BaseEntity<T> where T : struct
{
    [Key]
    public T Id { get; set; }
}

public class BaseEntity : BaseEntity<Guid>
{

}