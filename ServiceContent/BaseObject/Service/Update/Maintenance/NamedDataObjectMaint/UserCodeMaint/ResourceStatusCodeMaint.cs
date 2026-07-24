namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ResourceStatusCode.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceStatusCodeMaint : UserCodeMaint
    {
        public ResourceStatusCodeChanges? ObjectChanges { get; set; }

        public ResourceStatusCodeRef? ObjectToChange { get; set; }

    }
}
