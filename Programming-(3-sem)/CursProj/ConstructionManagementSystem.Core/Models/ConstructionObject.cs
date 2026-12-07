namespace ConstructionManagementSystem.Models
{
    public class ConstructionObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ObjectType Type { get; set; }
        public int SiteId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime PlannedEndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public decimal Budget { get; set; }
        public decimal ActualCost { get; set; }

        public int? Floors { get; set; }
        public string? BuildingMaterial { get; set; }
        public int? ApartmentsCount { get; set; }
        public string? SpanType { get; set; }
        public decimal? Width { get; set; }
        public int? LanesCount { get; set; }
    }
}