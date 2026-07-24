namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ResourceStatusCode.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceStatusCodeChanges : UserCodeChanges
    {
        public ResourceAvailabilityEnum? Availability { get; set; }

    }
}
