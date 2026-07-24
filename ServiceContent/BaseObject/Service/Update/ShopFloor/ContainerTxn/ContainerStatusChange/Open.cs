namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sets the container's status from close to active (open)
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class Open : ContainerStatusChange
    {
        public bool? IncludeChildren { get; set; }

        public ContainerStatusEnum? Status { get; set; }

    }
}
