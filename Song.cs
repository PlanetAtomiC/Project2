using System;

namespace PlaylistApp 
{
    public class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public int Duration { get; set; }
        public string Genre { get; set; }

        public Song(string title, string artist, string album, int duration, string genre)
        {
            Title = title;
            Artist = artist;
            Album = album;
            Duration = duration;
            Genre = genre;
        }

        public override string ToString()
        {
            TimeSpan duration_time = TimeSpan.FromSeconds(Duration);
            string display_string = $"{Title} - {Artist} | {Album} | {duration_time.Minutes:D2}:{duration_time.Seconds:D2} | {Genre}";

            return display_string;
        }
    }
}