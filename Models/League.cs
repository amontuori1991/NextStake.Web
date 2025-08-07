namespace NextStake.Web.Models
{
    public class League
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Logo { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string Flag { get; set; }
        public int? Import { get; set; }
        public string LicenseList { get; set; }
    }
}
