
namespace MaWeb.Domain.Entities.Common
{
    public class ContentEntity : BaseEntity
    {
        public int OwnerId { get; set; }
        public string Poster { get; set; }
        public bool IsVisible { get; set; }
        public string OwnerType { get; set; }
        public string Url { get; set; }
    }
}
