using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace PlaylistApp 
{
    public class Playlist
    {
        private SongNode? list_head;
        private SongNode? list_tail;
        private SongNode? current_song;

        const string FILE_PATH = "songs_dataset.csv";

        public Playlist()
        {
            list_head = null;
            list_tail = null;
            current_song = null;
        }

        
        public void LoadFromCSV()
        {
            if (!File.Exists(FILE_PATH))
            {
                Console.WriteLine("CSV file not found, creating a fresh playlist.");
                return;
            }

            string[] all_lines = File.ReadAllLines(FILE_PATH);

            if (all_lines.Length <= 1)
            {
                Console.WriteLine("Playlist loaded successfully. Total songs loaded: 0.");
                return;
            }

            string[] first_parts = all_lines[1].Split(',');
            int expected_parts;
            bool is_external_format = false;

            if (first_parts.Length >= 7 && first_parts[4].Contains(':'))
            {
                expected_parts = 7;
                is_external_format = true;
            }
            else
            {
                expected_parts = 5;
            }

            int songs_loaded = 0;

            for (int i = 1; i < all_lines.Length; i++)
            {
                string[] parts = all_lines[i].Split(',');

                if (parts.Length < expected_parts)
                {
                    continue;
                }

                string title, artist, album, genre;
                int duration_in_seconds = 0;

                if (is_external_format)
                {
                    title = parts[1];
                    artist = parts[2];
                    album = parts[3];
                    string duration_string = parts[4];
                    genre = parts[5];

                    if (TimeSpan.TryParseExact(duration_string, @"mm\:ss", null, out TimeSpan time_span))
                    {
                        duration_in_seconds = (int)time_span.TotalSeconds;
                    }
                    else continue;
                }
                else
                {
                    title = parts[0];
                    artist = parts[1];
                    album = parts[2];

                    if (!int.TryParse(parts[3], out duration_in_seconds)) continue;

                    genre = parts[4];
                }

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(artist) || duration_in_seconds <= 0)
                {
                    continue;
                }

                AddSong(new Song(title, artist, album, duration_in_seconds, genre), false);
                songs_loaded++;
            }

            current_song = list_head;

            Console.WriteLine($"Playlist loaded. Total songs loaded: {songs_loaded}.");
        }


        public void SaveToCSV()
        {
            List<string> lines_to_write = new List<string> { "Title,Artist,Album,Duration,Genre" };
            SongNode? temp_node = list_head;

            while (temp_node != null)
            {
                Song current_song_data = temp_node.Data; // temp_node is checked for null, so .Data is safe
                lines_to_write.Add($"{current_song_data.Title},{current_song_data.Artist},{current_song_data.Album},{current_song_data.Duration},{current_song_data.Genre}");
                temp_node = temp_node.Next;
            }

            File.WriteAllLines(FILE_PATH, lines_to_write);
        }

        public void AddSong(Song new_song, bool save_to_csv_after)
        {
            SongNode new_node = new SongNode(new_song);

            if (list_head == null)
            {
                list_head = new_node;
                list_tail = new_node;
                current_song = list_head;
                if (save_to_csv_after) SaveToCSV();
                return;
            }

            list_tail!.Next = new_node;
            new_node.Prev = list_tail;
            list_tail = new_node;

            if (save_to_csv_after) SaveToCSV();
        }

        public void AddSong(Song new_song)
        {
            AddSong(new_song, true);
        }

        public bool DeleteByTitle(string target_title)
        {
            SongNode? current_node = list_head;

            while (current_node != null)
            {
                if (current_node.Data.Title.Equals(target_title, StringComparison.OrdinalIgnoreCase))
                {
                    if (current_node == current_song)
                    {
                        current_song = current_node.Next ?? current_node.Prev;
                    }

                    if (current_node == list_head)
                    {
                        list_head = list_head!.Next;
                        if (list_head != null) list_head.Prev = null;
                        else list_tail = null;
                    }
                    else if (current_node == list_tail)
                    {
                        list_tail = list_tail!.Prev;
                        if (list_tail != null) list_tail.Next = null;
                    }
                    else
                    {
                        current_node.Prev!.Next = current_node.Next;
                        current_node.Next!.Prev = current_node.Prev;
                    }
                    SaveToCSV();
                    return true;
                }

                current_node = current_node.Next;
            }
            return false;
        }

        public bool DeleteByPosition(int position_to_delete)
        {
            if (position_to_delete < 1) return false;

            SongNode? current_node = list_head;
            int current_index = 1;

            while (current_node != null && current_index < position_to_delete)
            {
                current_node = current_node.Next;
                current_index++;
            }

            if (current_node == null) return false;

            if (current_node == current_song)
            {
                current_song = current_node.Next ?? current_node.Prev;
            }

            if (current_node == list_head)
            {
                list_head = list_head!.Next;
                if (list_head != null) list_head.Prev = null;
                else list_tail = null;
            }
            else if (current_node == list_tail)
            {
                list_tail = list_tail!.Prev;
                if (list_tail != null) list_tail.Next = null;
            }
            else
            {
                current_node.Prev!.Next = current_node.Next;
                current_node.Next!.Prev = current_node.Prev;
            }
            SaveToCSV();
            return true;
        }
        public void DisplayByArtist()
        {
            List<Song> song_list = new List<Song>();

            SongNode? temp_node = list_head;
            while (temp_node != null)
            {
                song_list.Add(temp_node.Data);
                temp_node = temp_node.Next;
            }

            song_list.Sort((a, b) => a.Artist.CompareTo(b.Artist));

            Console.WriteLine("\n--- Playlist Sorted by Artist (A-Z) ---");
            foreach (var song in song_list)
                Console.WriteLine(song);
            Console.WriteLine("---------------------------------------");
        }

        public void DisplayPlaylist()
        {
            Console.WriteLine("\n--- Current Playlist Order ---");

            if (list_head == null)
            {
                Console.WriteLine("Playlist is empty.");
                return;
            }

            SongNode? temp_node = list_head;
            while (temp_node != null)
            {
                Console.WriteLine(temp_node.Data);
                temp_node = temp_node.Next;
            }

            Console.WriteLine("--------------------------------");
        }


        public int Search(string target_title)
        {
            SongNode? current_node = list_head;
            int current_index = 1;

            while (current_node != null)
            {
                if (current_node.Data.Title.Equals(target_title, StringComparison.OrdinalIgnoreCase))
                    return current_index;

                current_node = current_node.Next;
                current_index++;
            }

            return -1;
        }

        public void Shuffle()
        {
            List<SongNode> node_list = new List<SongNode>();
            SongNode? temp_node = list_head;

            while (temp_node != null)
            {
                node_list.Add(temp_node);
                temp_node = temp_node.Next;
            }

            if (node_list.Count <= 1)
                return;

            Random random_gen = new Random();

            for (int i = 0; i < node_list.Count; i++)
            {
                int swap_index = random_gen.Next(node_list.Count);
                (node_list[i], node_list[swap_index]) = (node_list[swap_index], node_list[i]);
            }

            for (int i = 0; i < node_list.Count; i++)
            {
                //Fixed Accessing Prev/Next properties directly on list elements
                node_list[i].Prev = (i == 0) ? null : node_list[i - 1];
                node_list[i].Next = (i == node_list.Count - 1) ? null : node_list[i + 1];
            }

            list_head = node_list[0];
            list_tail = node_list[^1];
            current_song = list_head;
            SaveToCSV();
        }

        public void PlayNext()
        {
            if (list_head == null)
            {
                Console.WriteLine("List is empty.");
                return;
            }

            if (current_song == null)
            {
                current_song = list_head;
            }
            else if (current_song.Next != null)
            {
                current_song = current_song.Next;
            }
            else
            {
                current_song = list_head;
                Console.WriteLine("Reached the end of the playlist. Restarting from the top.");
            }

            Console.WriteLine($"Now Playing (Next): {current_song!.Data}");
        }

        public void PlayPrevious()
        {
            if (list_head == null)
            {
                Console.WriteLine("List is empty.");
                return;
            }

            if (current_song == null || current_song == list_head)
            {
                current_song = list_tail;
                Console.WriteLine("Reached the start of the playlist. Jumping to the end.");
            }
            else
            {
                current_song = current_song.Prev;
            }

            Console.WriteLine($"Now Playing (Previous): {current_song!.Data}");
        }

        public bool PlaySongLoop(string target_title, int loop_count)
        {
            SongNode? current_node = list_head;

            while (current_node != null)
            {
                if (current_node.Data.Title.Equals(target_title, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nLooping {target_title} {loop_count} times.");
                    current_song = current_node;

                    for (int i = 1; i <= loop_count; i++)
                    {
                        Console.WriteLine($"Loop {i}/{loop_count}: {current_node.Data}");
                    }
                    Console.WriteLine("Loop finished. Back to the menu.");
                    return true;
                }
                current_node = current_node.Next;
            }
            return false;
        }
    }
}