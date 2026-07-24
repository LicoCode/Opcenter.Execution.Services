namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Spec.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class SpecChanges : BusinessProcessSpecChanges
    {
        public OperationRef? Operation { get; set; }

    }
}
