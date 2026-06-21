
using System.ComponentModel.DataAnnotations;

namespace MaWeb.Domain.Entities.Common
{
    public class BaseId
    {
        [Key]
        public int Id { get; set; }
    }
}
