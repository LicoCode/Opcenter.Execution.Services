namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ComponentDefectReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class CompDefectReasonGroupMaint : UserCodeGroupMaint
    {
        public CompDefectReasonGroupChanges? ObjectChanges { get; set; }

        public ComponentDefectReasonGroupRef? ObjectToChange { get; set; }

    }
}
