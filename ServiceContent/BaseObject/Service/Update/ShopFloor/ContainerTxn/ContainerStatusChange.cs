namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The service used to change the status of the container
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class ContainerStatusChange : ContainerTxn
    {
        public ChangeStatusReasonRef? ChangeStatusReason { get; set; }

    }
}
