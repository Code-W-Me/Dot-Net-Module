using Observerpattern.Subscribers;
using Observerpattern.YouTubeChannel;

namespace Observerpattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YoutubeChannel("ODRGamer");
            var yash = new Subscriber("yash");
            var Piyush = new Subscriber("Piyush");
            var Dinesh = new Subscriber("Dinesh");

            // subscribe
            channel.newVideoUploaded += yash.ReciveNotification;
            channel.newVideoUploaded += Piyush.ReciveNotification;
            channel.newVideoUploaded += Dinesh.ReciveNotification;

            //notify  all subscriber
            channel.uploadVideo("About Observer Design Pattern");

            Console.WriteLine("Piyush has unsubscribe the  Channel");
            channel.newVideoUploaded -= Piyush.ReciveNotification;
            var Tom = new Subscriber("Tome");
            channel.newVideoUploaded += Tom.ReciveNotification;
            channel.newVideoUploaded += Piyush.ReciveNotification;

            channel.uploadVideo("Factory Design Pattern");
        }
    }
}
