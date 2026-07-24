namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for StartReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class StartReasonMaint : UserCodeWithWMMaint
    {
        public StartReasonChanges? ObjectChanges { get; set; }

        public StartReasonRef? ObjectToChange { get; set; }

    }
}
