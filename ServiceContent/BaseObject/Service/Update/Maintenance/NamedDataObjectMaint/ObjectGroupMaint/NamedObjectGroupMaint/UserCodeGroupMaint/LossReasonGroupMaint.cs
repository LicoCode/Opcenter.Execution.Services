namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for LossReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class LossReasonGroupMaint : UserCodeGroupMaint
    {
        public LossReasonGroupChanges? ObjectChanges { get; set; }

        public LossReasonGroupRef? ObjectToChange { get; set; }

    }
}
