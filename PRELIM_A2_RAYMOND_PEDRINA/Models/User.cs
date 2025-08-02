namespace PRELIM_A2_RAYMOND_PEDRINA.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public List<BorrowedBook> BorrowedBooks { get; set; }
    }
}
