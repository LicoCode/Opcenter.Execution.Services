namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for LossReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class LossReasonMaint : UserCodeMaint
    {
        public LossReasonChanges? ObjectChanges { get; set; }

        public LossReasonRef? ObjectToChange { get; set; }

    }
}
