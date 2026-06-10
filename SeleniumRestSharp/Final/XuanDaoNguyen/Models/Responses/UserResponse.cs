namespace XuanDaoNguyen.Models.Responses
{
    public class UserResponse
    {
        public string userId { get; set; }
        public string username { get; set; }
        public List<BookModel> Books { get; set; }
    }
}