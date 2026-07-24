namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sets the container's status from active to close
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Close : ContainerStatusChange
    {
        public ContainerStatusEnum? Status { get; set; }

    }
}
