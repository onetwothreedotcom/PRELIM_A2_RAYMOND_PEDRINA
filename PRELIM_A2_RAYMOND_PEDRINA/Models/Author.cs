namespace PRELIM_A2_RAYMOND_PEDRINA.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Book> Books { get; set; }
    }
}
