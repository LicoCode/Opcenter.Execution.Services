namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for HoldReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class HoldReasonMaint : UserCodeWithWMMaint
    {
        public HoldReasonChanges? ObjectChanges { get; set; }

        public HoldReasonRef? ObjectToChange { get; set; }

    }
}
