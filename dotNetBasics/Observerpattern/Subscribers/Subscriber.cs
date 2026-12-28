using System;
using System.Collections.Generic;
using System.Text;

namespace Observerpattern.Subscribers
{
    internal class Subscriber
    {
        private string subscriberName;
        public Subscriber(string name)
                {
            subscriberName = name;
                }
        public void ReciveNotification(string videoTitle)
        {
            Console.WriteLine($"{subscriberName}: You have recived notification: New Video Uploaded - {videoTitle}");
        }
    }
}
