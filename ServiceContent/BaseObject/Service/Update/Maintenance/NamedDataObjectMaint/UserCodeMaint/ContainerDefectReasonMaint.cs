namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ContainerDefectReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerDefectReasonMaint : UserCodeMaint
    {
        public ContainerDefectReasonChanges? ObjectChanges { get; set; }

        public ContainerDefectReasonRef? ObjectToChange { get; set; }

    }
}
