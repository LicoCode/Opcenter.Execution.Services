namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Associating a Hold Code with a Container prevents transactions from being performed for that Container. Hold Codes are User Defined to provide multiple descriptions (reasons) for Holds.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class HoldReasonRef : UserCodeWithWMRef
    {
        public HoldReasonRef(string Name) : base(Name){}
    }
}
