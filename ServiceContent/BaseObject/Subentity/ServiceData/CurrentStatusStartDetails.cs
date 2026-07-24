namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description StartDetails related to the Current Status of a Container will go here
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class CurrentStatusStartDetails : ServiceData
    {
        public WorkflowRef? Workflow { get; set; }

    }
}
