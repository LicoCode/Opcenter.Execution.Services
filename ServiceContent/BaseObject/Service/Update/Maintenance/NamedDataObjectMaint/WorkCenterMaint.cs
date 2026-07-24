namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for WorkCenter.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class WorkCenterMaint : NamedDataObjectMaint
    {
        public WorkCenterChanges? ObjectChanges { get; set; }

        public WorkCenterRef? ObjectToChange { get; set; }

    }
}
