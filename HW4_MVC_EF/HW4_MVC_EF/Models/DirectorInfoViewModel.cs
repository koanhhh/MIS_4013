namespace HW4_MVC_EF.Models
{
    public class DirectorInfoViewModel
    {
        public Director Director { get; set; } = default!;   // chứa thông tin đạo diễn
        public List<Movie> Movies { get; set; } = new();      // chứa danh sách các phim của đạo diễn
    }
}
