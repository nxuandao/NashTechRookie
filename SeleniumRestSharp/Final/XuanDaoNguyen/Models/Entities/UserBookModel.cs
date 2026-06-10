public class UserBookModel
{
    public string userId { get; set; }
    public List<IsbnModel> collectionOfIsbns { get; set; }

    public class IsbnModel
    {
        public string isbn { get; set; }
    }
}