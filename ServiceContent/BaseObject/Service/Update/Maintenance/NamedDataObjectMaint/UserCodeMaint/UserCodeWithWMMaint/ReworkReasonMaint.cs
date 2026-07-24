namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ReworkReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ReworkReasonMaint : UserCodeWithWMMaint
    {
        public ReworkReasonChanges? ObjectChanges { get; set; }

        public ReworkReasonRef? ObjectToChange { get; set; }

    }
}
