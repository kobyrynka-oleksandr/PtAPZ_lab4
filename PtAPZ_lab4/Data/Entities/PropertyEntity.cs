namespace PtAPZ_lab4.Data.Entities
{
    public class PropertyEntity
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PropertyType { get; set; } 
        public string City { get; set; }
        public decimal Price { get; set; }
        public decimal Area { get; set; }
        public int Rooms { get; set; }
        public string Status { get; set; } = "pending";
        public int OwnerId { get; set; }
    }
}