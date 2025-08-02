namespace PRELIM_A2_RAYMOND_PEDRINA.Models
{
    public class Book
    {
       
        public int Id { get; set; }

        public string Title { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public int GenreId { get; set; }
        public Genre Genre { get; set; }


        public string ISBN { get; set; }


        public DateTime DatePublished { get; set; }

        public bool IsAvailable { get; set; }


}
}
