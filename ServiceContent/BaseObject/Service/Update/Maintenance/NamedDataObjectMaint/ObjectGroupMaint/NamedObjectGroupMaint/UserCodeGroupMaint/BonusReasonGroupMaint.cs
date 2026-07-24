namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for BonusReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BonusReasonGroupMaint : UserCodeGroupMaint
    {
        public BonusReasonGroupChanges? ObjectChanges { get; set; }

        public BonusReasonGroupRef? ObjectToChange { get; set; }

    }
}
