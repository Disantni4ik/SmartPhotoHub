namespace SmartPhotoHub.Models
{
    public class Photo
    {
        public int Id { get; set; }
        public string UrlPath { get; set; }
        public virtual ICollection<PhotoTag> Tags { get; set; }
    }
}
