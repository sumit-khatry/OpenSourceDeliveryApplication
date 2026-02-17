namespace OpenSourceDeliveryService.Model.ResponseModel
{
    public class RoutesResponseModel
    {
        public int RouteId { get; set; }
        public string RouteName { get; set; }
        = string.Empty;
        public string RouteDescription { get; set; }
        = string.Empty;
        public int Stops { get; set; }
        public int PackageCount { get; set; }
        public string PackageDescription { get; set; } = string.Empty;
    }
}
