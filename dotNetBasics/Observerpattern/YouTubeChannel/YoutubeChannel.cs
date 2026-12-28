using System;
using System.Collections.Generic;
using System.Text;

namespace Observerpattern.YouTubeChannel
{
    internal class YoutubeChannel
    {
        private string _ChannelName;
        public YoutubeChannel(string name)
                {
            _ChannelName = name;
                }
        // delegate
        public delegate void VideoUploadedHandler(string videoTitle);
        //event
        public event VideoUploadedHandler newVideoUploaded;

        public void uploadVideo(string videoTitle)
        {
            Console.WriteLine($"{_ChannelName} Uploaded new Video of Title : {videoTitle}");
            newVideoUploaded?.Invoke(videoTitle);
        }

    }
}
