namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for PriorityCode.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class PriorityCodeMaint : UserCodeWithWMMaint
    {
        public PriorityCodeChanges? ObjectChanges { get; set; }

        public PriorityCodeRef? ObjectToChange { get; set; }

    }
}
