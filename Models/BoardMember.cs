namespace KanbanApi.Models
{
    public class BoardMember
    {
        public int BoardId { get; set; }
        public Board Board { get; set; }
        public BoardRole Role { get; set; }
        public ApplicationUser User { get; set; }

    }
}
