namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for WorkCenter.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class WorkCenterChanges : NamedDataObjectChanges
    {
        public ResourceGroupRef? ResourceGroup { get; set; }

    }
}
