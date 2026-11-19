using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the YouTubeVideos Project.");

        List<Video> videos = new List<Video>();

        Video video1 = new Video("Learn C# in 25 minutes", "Code'sy", 600);
        video1.AddComment(new Comment("Josh", "Very clear, thanks for the help bro!"));
        video1.AddComment(new Comment("Laia", "Now I finally get classes"));
        video1.AddComment(new Comment("Harry", "Can you make one about lists? Pls"));
        videos.Add(video1);

        Video video2 = new Video("New Pixel Phone Review", "TechRev", 845);
        video2.AddComment(new Comment("Karl", "The camera looks great!"));
        video2.AddComment(new Comment("Sophia", "It is too expensive for me."));
        video2.AddComment(new Comment("George", "Nice review of the battery"));
        video2.AddComment(new Comment("Kelanhy", "You convinced me, I will buy it!"));
        videos.Add(video2);

        Video video3 = new Video("Easy Pancake Recipe", "CookHm", 420);
        video3.AddComment(new Comment("Petter", "Best pancake I have ever tried."));
        video3.AddComment(new Comment("Ross", "I made them yesterday and they were great!!"));
        video3.AddComment(new Comment("Mike", "I needed a little more sugar."));
        videos.Add(video3);

        Video video4 = new Video("Home Workout for Beginners", "FitLife", 1200);
        video4.AddComment(new Comment("Elena", "I finished week 1 already"));
        video4.AddComment(new Comment("Diego", "Great worout for beginners."));
        video4.AddComment(new Comment("Valeria", "My legs hurt so much, haha."));
        videos.Add(video4);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthSeconds()} seconds");
            Console.WriteLine($"Number of comments: {video.GetCommentCount()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($" - {comment.GetName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}