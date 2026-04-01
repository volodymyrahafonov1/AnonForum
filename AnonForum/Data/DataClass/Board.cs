namespace AnonForum.Data.DataClass
{
    public class Board
    {
        public int Id { get; set; }
        public string BoardName { get; set; } = String.Empty;
        public string BoardDescription { get; set; } = String.Empty;
        public string BoardSymbols { get; set; } = String.Empty;
    }
}
