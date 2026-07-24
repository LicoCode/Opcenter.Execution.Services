namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Used to encapsulate the common behaviour of the Hold and Release transactions.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class HoldStatusTxn : ContainerTxn
    {
        public HoldReasonRef? HoldReason { get; set; }

    }
}
