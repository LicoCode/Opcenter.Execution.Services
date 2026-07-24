namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ReleaseReason
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ReleaseReasonMaint : UserCodeMaint
    {
        public ReleaseReasonChanges? ObjectChanges { get; set; }

        public ReleaseReasonRef? ObjectToChange { get; set; }

    }
}
