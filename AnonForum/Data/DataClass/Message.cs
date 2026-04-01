namespace AnonForum.Data.DataClass
{
    public class Message
    {
        public int Id { get; set; }
        public string MessageText { get; set; } = String.Empty;
        public DateTime createdOn { get; set; }
        public int ThreadOnId { get; set; }
    }
}
