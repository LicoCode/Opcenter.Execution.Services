namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ResourceStatusCode.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceStatusCodeMaint : UserCodeMaint
    {
        public ResourceStatusCodeChanges? ObjectChanges { get; set; }

        public ResourceStatusCodeRef? ObjectToChange { get; set; }

    }
}
