namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ResourceStatusReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceStatusReasonMaint : UserCodeMaint
    {
        public ResourceStatusReasonChanges? ObjectChanges { get; set; }

        public ResourceStatusReasonRef? ObjectToChange { get; set; }

    }
}
