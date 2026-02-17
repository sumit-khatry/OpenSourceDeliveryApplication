namespace OpenSourceDeliveryService.Model.RequestModel
{
    public class RoutesRequestModel
    {
        public int RouteID { get; set; }
        public int Stops{ get; set; }
        public int PackageCount { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string postalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;


    }
}
