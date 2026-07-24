namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ContainerDefectReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContainerDefectReasonMaint : UserCodeMaint
    {
        public ContainerDefectReasonChanges? ObjectChanges { get; set; }

        public ContainerDefectReasonRef? ObjectToChange { get; set; }

    }
}
