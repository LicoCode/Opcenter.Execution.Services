namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description An Operation is a manufacturing or processing point where inventory and production activities are tracked. The Operation describes such things as the reason codes, the work center, and the allowed transactions for the movement of material through  a workflow step. In contrast, specifications define the specific processing that is performed at an operation.The Operation also provides the general rules for the process and provides a general reporting construct. An Operation is referenced by a specification at a workflow step. 
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OperationRef : NamedDataObject
    {
        public OperationRef(string Name) : base(Name){}
    }
}
