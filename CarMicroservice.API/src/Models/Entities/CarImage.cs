namespace CarMicroservice.API.src.Models.Entities
{
    public class CarImage : Base
    {
        public required string Filename { get; set; }

        public required string FileExtension { get; set; }

        public required int FileSize { get; set; }

        public required Guid CarId { get; set; }

        public required int Position { get; set; }

        public required bool DefaultImage { get; set; }

        public required bool Active { get; set; }

        public Car? Car { get; set; }
    }
}
