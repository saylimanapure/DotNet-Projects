namespace _18_ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YoutubeChannel("TechWorld");
            var Sayli = new Subscriber("Sayli");
            var Riya = new Subscriber("Riya");
            var Priya = new Subscriber("Priya");

            channel.NewVideoUploaded += Sayli.ReceiveNotification;
            channel.NewVideoUploaded += Riya.ReceiveNotification;
            channel.NewVideoUploaded += Priya.ReceiveNotification;

            channel.UploadVideo("Observer Pattern in C#");

            //Console.WriteLine();

        }
    }

    //PUBLISHER
    public class YoutubeChannel
    {
        private string _channelName;

        public YoutubeChannel(string name)
        {
            _channelName = name;
        }

        //DELEGATE
        public delegate void VideoUploadedHandler(string videoTitle);

        //EVENT
        public event VideoUploadedHandler NewVideoUploaded;

        public void UploadVideo(string videoTitle)
        {
            Console.WriteLine($"\n{_channelName} uploaded a new video : {videoTitle}");

            NewVideoUploaded?.Invoke(videoTitle);
        }

    }


    //OBSERVER
    public class Subscriber
    {
       private string _SubscriberName;
       
        public Subscriber(string name)
        {
            _SubscriberName = name;
        }
        public void ReceiveNotification(string videoTitle)
        {
            Console.WriteLine($"{_SubscriberName} received notification for new video: {videoTitle}");
        }
    }

}
