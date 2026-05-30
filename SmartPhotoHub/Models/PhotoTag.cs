
namespace SmartPhotoHub.Models
{
    public class PhotoTag
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PhotoId { get; set; }
        public virtual Photo Photo { get; set; }
    }
}
