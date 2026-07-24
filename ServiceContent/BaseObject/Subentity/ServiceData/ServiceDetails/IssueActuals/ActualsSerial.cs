namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Used for Serialized Container Issues
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ActualsSerial : IssueActuals
    {
        public ContainerRef? FromContainer { get; set; }

    }
}
