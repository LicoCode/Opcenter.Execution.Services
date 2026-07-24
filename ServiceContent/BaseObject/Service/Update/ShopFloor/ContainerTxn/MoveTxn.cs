namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The move service sends a container from one step in the workflow to another step in the workflow.  It also resets the "Current Thruput Quantity" information and resets the "InProcess" attribute of the container to "False".
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class MoveTxn : ContainerTxn
    {
        public ResourceRef? Resource { get; set; }

        public StepRef? ToStep { get; set; }

        public WorkflowRef? ToWorkflow { get; set; }

    }
}
