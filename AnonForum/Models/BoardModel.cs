using AnonForum.Data.DataClass;

namespace AnonForum.Models
{
    public class BoardModel
    {
        public List<Board>? boards;
        public Board? selectedBoard;
        public List<ThreadMessages>? threads;
    }
}
