namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The service used to change the status of the container
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class ContainerStatusChange : ContainerTxn
    {
        public ChangeStatusReasonRef? ChangeStatusReason { get; set; }

    }
}
