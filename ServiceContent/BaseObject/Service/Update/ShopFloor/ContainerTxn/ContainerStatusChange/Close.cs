namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sets the container's status from active to close
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class Close : ContainerStatusChange
    {
        public ContainerStatusEnum? Status { get; set; }

    }
}
