namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ComponentDefectReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ComponentDefectReasonMaint : UserCodeMaint
    {
        public ComponentDefectReasonChanges? ObjectChanges { get; set; }

        public ComponentDefectReasonRef? ObjectToChange { get; set; }

    }
}
