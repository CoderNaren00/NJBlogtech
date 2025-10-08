namespace NJBlogtech.Models
{
    public class Post
    {
       public int id { get; set; }
       public string Title { get; set; }

        public string Content { get; set; }

        public string Author { get; set; }
        
        public string FeatureImagePath { get; set; }
    }
}
