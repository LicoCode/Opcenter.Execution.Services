namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ContainerDefectReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContDefectReasonGroupMaint : UserCodeGroupMaint
    {
        public ContDefectReasonGroupChanges? ObjectChanges { get; set; }

        public ContainerDefectReasonGroupRef? ObjectToChange { get; set; }

    }
}
