namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A rework transaction is used to perform extra processing on a container, usually to correct a problem detected in processing that has already been performed, and needs to be re-done.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Rework : MoveTxn
    {
        public ReworkPathRef? Path { get; set; }

        public ReworkReasonRef? ReworkReason { get; set; }

    }
}
