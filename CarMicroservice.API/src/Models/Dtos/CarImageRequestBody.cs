namespace CarMicroservice.API.src.Models.Dtos
{
    public class CarImageRequestBody
    {
        public required string Filename { get; set; }

        public required string FileExtension { get; set; }

        public required int FileSize { get; set; }

        public required int Position { get; set; }

        public required bool DefaultImage { get; set; }
    }
}
