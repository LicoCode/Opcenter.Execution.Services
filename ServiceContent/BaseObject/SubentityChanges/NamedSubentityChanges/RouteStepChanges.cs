namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A step in an ERPRoute, which is the closest ERP concept to an InSite workflow.  ERP Route Steps are usually defined at a more summarized level than InSite workflow steps.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class RouteStepChanges : NamedSubentityChanges
    {
        public string? Description { get; set; }

        public string? ERPOperation { get; set; }

        public string? Sequence { get; set; }

    }
}
