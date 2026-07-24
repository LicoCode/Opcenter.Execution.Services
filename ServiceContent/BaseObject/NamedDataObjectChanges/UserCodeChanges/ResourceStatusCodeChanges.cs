namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ResourceStatusCode.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceStatusCodeChanges : UserCodeChanges
    {
        public ResourceAvailabilityEnum? Availability { get; set; }

    }
}
