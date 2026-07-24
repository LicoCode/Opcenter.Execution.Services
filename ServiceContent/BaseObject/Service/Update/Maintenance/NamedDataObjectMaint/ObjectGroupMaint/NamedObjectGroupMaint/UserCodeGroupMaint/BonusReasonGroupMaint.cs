namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for BonusReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BonusReasonGroupMaint : UserCodeGroupMaint
    {
        public BonusReasonGroupChanges? ObjectChanges { get; set; }

        public BonusReasonGroupRef? ObjectToChange { get; set; }

    }
}
