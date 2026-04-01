namespace AnonForum.Data.DataClass
{
    public class ThreadMessages
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public DateTime CreatedOn { get; set; }
        public int BoardOnId { get; set; }
    }
}
