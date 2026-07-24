namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Used to encapsulate the common behaviour of the Hold and Release transactions.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class HoldStatusTxn : ContainerTxn
    {
        public HoldReasonRef? HoldReason { get; set; }

    }
}
