namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Performs maintenance on the ReturnDifferenceReason CDO instances
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class RemoveDifferenceReasonMaint : UserCodeMaint
    {
        public RemoveDifferenceReasonChanges? ObjectChanges { get; set; }

        public RemoveDifferenceReasonRef? ObjectToChange { get; set; }

    }
}
