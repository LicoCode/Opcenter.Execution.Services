namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Is a service used to release a container and its ancestors that were held.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Release : HoldStatusTxn
    {
        public ReleaseReasonRef? ReleaseReason { get; set; }

    }
}
