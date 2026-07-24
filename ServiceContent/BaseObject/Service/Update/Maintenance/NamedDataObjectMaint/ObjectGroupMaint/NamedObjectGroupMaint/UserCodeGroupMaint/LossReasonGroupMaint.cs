namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for LossReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class LossReasonGroupMaint : UserCodeGroupMaint
    {
        public LossReasonGroupChanges? ObjectChanges { get; set; }

        public LossReasonGroupRef? ObjectToChange { get; set; }

    }
}
