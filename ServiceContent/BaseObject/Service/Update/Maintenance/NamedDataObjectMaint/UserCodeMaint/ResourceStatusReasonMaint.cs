namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ResourceStatusReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceStatusReasonMaint : UserCodeMaint
    {
        public ResourceStatusReasonChanges? ObjectChanges { get; set; }

        public ResourceStatusReasonRef? ObjectToChange { get; set; }

    }
}
