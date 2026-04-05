namespace PtAPZ_lab4.Application.DTOs
{
    public class SearchListingsQuery
    {
        public string? City { get; set; }
        public decimal? PriceMin { get; set; }
        public decimal? PriceMax { get; set; }
        public int? Rooms { get; set; }
        public string? PropertyType { get; set; }
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 20;
        public string? SortBy { get; set; }
    }
}