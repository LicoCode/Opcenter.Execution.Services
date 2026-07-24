namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintains the IssueDifferenceReason codes
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class IssueDifferenceReasonMaint : UserCodeMaint
    {
        public IssueDifferenceReasonChanges? ObjectChanges { get; set; }

        public IssueDifferenceReasonRef? ObjectToChange { get; set; }

    }
}
