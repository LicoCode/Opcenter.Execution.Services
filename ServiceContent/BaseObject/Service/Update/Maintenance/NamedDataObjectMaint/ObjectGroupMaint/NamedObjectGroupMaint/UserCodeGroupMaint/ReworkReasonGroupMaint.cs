namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ReworkReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ReworkReasonGroupMaint : UserCodeGroupMaint
    {
        public ReworkReasonGroupChanges? ObjectChanges { get; set; }

        public ReworkReasonGroupRef? ObjectToChange { get; set; }

    }
}
