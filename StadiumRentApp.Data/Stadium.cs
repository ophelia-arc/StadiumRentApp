namespace StadiumRentApp.Data
{
    public class Stadium
    {
        public int StadiumId { get; set; }
        public string Name { get; set; }
        public string District { get; set; }
        public string FieldType { get; set; }
        public decimal BasePrice { get; set; }
    }
}
