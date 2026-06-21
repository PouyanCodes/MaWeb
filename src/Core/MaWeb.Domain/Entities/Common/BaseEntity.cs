
namespace MaWeb.Domain.Entities.Common
{
    public class BaseEntity : BaseId
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
