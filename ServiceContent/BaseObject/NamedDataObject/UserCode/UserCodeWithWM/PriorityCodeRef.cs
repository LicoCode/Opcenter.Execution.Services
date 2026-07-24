namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description An instance of a Priority Code is one method used to assign a processing priority to a Container. Each Priority Code includes a description and a Relative Priority value. The Relative Priority value is used to sequence Containers for dispatching (independent of the Code name or description). Priority Codes are only one of the algorithms used to determine a numeric value for Scheduling and Dispatching.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PriorityCodeRef : UserCodeWithWMRef
    {
        public PriorityCodeRef(string Name) : base(Name){}
    }
}
