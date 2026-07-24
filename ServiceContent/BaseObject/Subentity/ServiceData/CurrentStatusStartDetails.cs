namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description StartDetails related to the Current Status of a Container will go here
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class CurrentStatusStartDetails : ServiceData
    {
        public WorkflowRef? Workflow { get; set; }

    }
}
