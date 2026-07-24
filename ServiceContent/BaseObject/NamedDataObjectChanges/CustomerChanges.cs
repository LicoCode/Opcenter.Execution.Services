namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Customer.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class CustomerChanges : NamedDataObjectChanges
    {
        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? City { get; set; }

        public string? Company { get; set; }

        public string? Country { get; set; }

        public string? PhoneNumber { get; set; }

        public string? State { get; set; }

        public string? WebSite { get; set; }

    }
}
