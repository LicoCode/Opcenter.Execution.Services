namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Resource Status Code is provides a description of the current availability for a Resource. This value is used for inquiry and in reporting. (Mean Time Between Failure, Mean Time to Repair, Time at Status, etc.).Additionally, a Resource Status code identifies the default “Next” (Production) Transaction for a Resource. This is intended to be a simple implementation of a Resource Status Flow (Resource Workflow).
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceStatusCodeRef : UserCodeRef
    {
        public ResourceStatusCodeRef(string Name) : base(Name){}
    }
}
