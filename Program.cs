using System;

namespace PlaylistApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Playlist my_playlist = new Playlist();

            my_playlist.LoadFromCSV();

            bool is_running = true;

            while (is_running)
            {
                Console.WriteLine("  Music Manager Menu \n");
                Console.WriteLine("1. Add a song \n");
                Console.WriteLine("2. Delete by Song Title\n");
                Console.WriteLine("3. Delete by List Position\n");
                Console.WriteLine("4. Show playlist, sorted by Artist\n");
                Console.WriteLine("5. Show playlist\n");
                Console.WriteLine("6. Find a song by Title\n");
                Console.WriteLine("7. Shuffle \n");
                Console.WriteLine(" Playback Controls \n");
                Console.WriteLine("8. Play Next Song \n");
                Console.WriteLine("9. Play Previous Song \n");
                Console.WriteLine("10. Loop a specific song X times\n");
                Console.WriteLine("0. EXIT & Close\n");
                Console.Write("Your choice: \n");

                string user_choice = Console.ReadLine()!;

                switch (user_choice)
                {
                    case "1":
                        // Add Song
                        Console.Write("Title: ");
                        string song_title = Console.ReadLine()!;
                        Console.Write("Artist: ");
                        string song_artist = Console.ReadLine()!;
                        Console.Write("Album: ");
                        string song_album = Console.ReadLine()!;
                        Console.Write("Duration (in seconds): ");

                        if (!int.TryParse(Console.ReadLine(), out int song_duration))
                        {
                            Console.WriteLine("Duration input failed. Song not added.");
                            break;
                        }
                        Console.Write("Genre: ");
                        string song_genre = Console.ReadLine()!;

                        my_playlist.AddSong(new Song(song_title, song_artist, song_album, song_duration, song_genre));
                        Console.WriteLine("Song added.");
                        break;

                    case "2":
                        // Delete by title
                        Console.Write("Which song title to delete?: ");
                        string del_title = Console.ReadLine()!;

                        if (my_playlist.DeleteByTitle(del_title))
                            Console.WriteLine("Song deleted successfully.");
                        else
                            Console.WriteLine("Couldn't find that one, sorry.");
                        break;

                    case "3":
                        // delete by position
                        Console.Write("Enter the position number to delete: ");

                        if (!int.TryParse(Console.ReadLine(), out int pos_to_delete))
                        {
                            Console.WriteLine("That's not a valid number.");
                            break;
                        }

                        if (my_playlist.DeleteByPosition(pos_to_delete))
                            Console.WriteLine("Song deleted successfully.");
                        else
                            Console.WriteLine("Position out of bounds.");
                        break;

                    case "4":
                        my_playlist.DisplayByArtist();
                        break;

                    case "5":
                        my_playlist.DisplayPlaylist();
                        break;

                    case "6":
                        // Search by title
                        Console.Write("Title to search for: ");
                        string search_term = Console.ReadLine()!;
                        int found_index = my_playlist.Search(search_term);

                        if (found_index != -1)
                            Console.WriteLine($"Found it at position {found_index}.");
                        else
                            Console.WriteLine("Not in the list.");
                        break;

                    case "7":
                        // shuffle
                        my_playlist.Shuffle();
                        Console.WriteLine("Playlist shuffled.");
                        break;

                    case "8":
                        // play Next Song
                        my_playlist.PlayNext();
                        break;

                    case "9":
                        // play Previous Song
                        my_playlist.PlayPrevious();
                        break;

                    case "10":
                        // loop Specific Song
                        Console.Write("Song title to loop: ");
                        string loop_song_title = Console.ReadLine()!;
                        Console.Write("How many times to loop it?: ");

                        if (!int.TryParse(Console.ReadLine(), out int loop_count) || loop_count <= 0)
                        {
                            Console.WriteLine("Loop count must be a positive number.");
                            break;
                        }

                        if (!my_playlist.PlaySongLoop(loop_song_title, loop_count))
                            Console.WriteLine("Can't loop that song, it wasn't found.");
                        break;

                    case "0":
                        is_running = false;
                        Console.WriteLine("Exiting app...");
                        break;

                    default:
                        Console.WriteLine("That's not an option.");
                        break;
                }
            }
        }
    }
}