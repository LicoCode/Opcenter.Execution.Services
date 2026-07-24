namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for WorkCenter.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class WorkCenterChanges : NamedDataObjectChanges
    {
        public ResourceGroupRef? ResourceGroup { get; set; }

    }
}
