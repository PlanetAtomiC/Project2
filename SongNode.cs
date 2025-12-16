namespace PlaylistApp 
{
    public class SongNode
    {
        public Song Data { get; set; }
        public SongNode? Next { get; set; }
        public SongNode? Prev { get; set; }

        public SongNode(Song initial_data)
        {
            Data = initial_data;
            Next = null;
            Prev = null;
        }
    }
}