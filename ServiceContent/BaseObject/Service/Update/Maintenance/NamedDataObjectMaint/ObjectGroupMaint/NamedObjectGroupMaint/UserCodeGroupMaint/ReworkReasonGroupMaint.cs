namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ReworkReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ReworkReasonGroupMaint : UserCodeGroupMaint
    {
        public ReworkReasonGroupChanges? ObjectChanges { get; set; }

        public ReworkReasonGroupRef? ObjectToChange { get; set; }

    }
}
