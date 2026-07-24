namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Resource Status Reason Code is used to provide an added level of detail describing the reason for the current status of a Resource. For example, the current status may be REPAIR. A Status Reason Code can be used to provide additional details such as the type of repair that is being performed. This detail is included in the transaction history, which makes it available for Analysis Reporting.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceStatusReasonRef : UserCodeRef
    {
        public ResourceStatusReasonRef(string Name) : base(Name){}
    }
}
