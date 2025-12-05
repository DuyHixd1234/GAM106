namespace WebApplication1.ViewModels
{
    public class RatingVM
    {
        public string NameRegion { get; set; } = string.Empty;
        public List<UserResultSum> UserResultSums { get; set; } = new List<UserResultSum>();
    }

    public class UserResultSum
    {
        public string NameUser { get; set; } = string.Empty;
        public int SumScore { get; set; }
        public int SumLevel { get; set; }
    }
}
