namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ComponentDefectReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class CompDefectReasonGroupMaint : UserCodeGroupMaint
    {
        public CompDefectReasonGroupChanges? ObjectChanges { get; set; }

        public ComponentDefectReasonGroupRef? ObjectToChange { get; set; }

    }
}
