namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for WorkCenter.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class WorkCenterMaint : NamedDataObjectMaint
    {
        public WorkCenterChanges? ObjectChanges { get; set; }

        public WorkCenterRef? ObjectToChange { get; set; }

    }
}
