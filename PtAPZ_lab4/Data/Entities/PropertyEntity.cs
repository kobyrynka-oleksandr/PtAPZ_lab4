namespace PtAPZ_lab4.Data.Entities
{
    public class PropertyEntity
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string City { get; set; }
        public decimal Price { get; set; }
        public bool IsApproved { get; set; }
        public int OwnerId { get; set; }
    }
}
