namespace XuanDaoNguyen.Models.Entities.UserModel
{
public class UserModel
    {
        public string userId { get; set; }
        public string username { get; set; }
        public List <BookModel> Books { get; set; }
    }

}