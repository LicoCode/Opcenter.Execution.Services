namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for PriorityCode.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PriorityCodeMaint : UserCodeWithWMMaint
    {
        public PriorityCodeChanges? ObjectChanges { get; set; }

        public PriorityCodeRef? ObjectToChange { get; set; }

    }
}
