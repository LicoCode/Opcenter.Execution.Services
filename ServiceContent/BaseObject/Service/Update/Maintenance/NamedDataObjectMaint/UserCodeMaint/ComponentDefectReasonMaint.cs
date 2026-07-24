namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ComponentDefectReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ComponentDefectReasonMaint : UserCodeMaint
    {
        public ComponentDefectReasonChanges? ObjectChanges { get; set; }

        public ComponentDefectReasonRef? ObjectToChange { get; set; }

    }
}
