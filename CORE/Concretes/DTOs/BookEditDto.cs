namespace CORE.Concretes.DTOs
{
    public class BookEditDto : BookCreateDto
    {
        public int Id { get; set; }

        public int LoadedStock { get; set; }
    }
}
