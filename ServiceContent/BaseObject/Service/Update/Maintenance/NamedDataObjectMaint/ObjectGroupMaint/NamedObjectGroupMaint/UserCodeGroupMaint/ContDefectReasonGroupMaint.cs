namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ContainerDefectReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContDefectReasonGroupMaint : UserCodeGroupMaint
    {
        public ContDefectReasonGroupChanges? ObjectChanges { get; set; }

        public ContainerDefectReasonGroupRef? ObjectToChange { get; set; }

    }
}
