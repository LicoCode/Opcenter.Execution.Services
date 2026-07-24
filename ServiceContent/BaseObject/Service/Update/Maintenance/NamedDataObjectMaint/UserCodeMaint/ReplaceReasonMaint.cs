namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Reason codes for replacing container
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ReplaceReasonMaint : UserCodeMaint
    {
        public ReplaceReasonChanges? ObjectChanges { get; set; }

        public ReplaceReasonRef? ObjectToChange { get; set; }

    }
}
