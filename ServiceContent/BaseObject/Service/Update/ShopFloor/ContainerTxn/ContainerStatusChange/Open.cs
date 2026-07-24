namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sets the container's status from close to active (open)
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Open : ContainerStatusChange
    {
        public bool? IncludeChildren { get; set; }

        public ContainerStatusEnum? Status { get; set; }

    }
}
