namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Is a service used to release a container and its ancestors that were held.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class Release : HoldStatusTxn
    {
        public ReleaseReasonRef? ReleaseReason { get; set; }

    }
}
