namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ReworkReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ReworkReasonMaint : UserCodeWithWMMaint
    {
        public ReworkReasonChanges? ObjectChanges { get; set; }

        public ReworkReasonRef? ObjectToChange { get; set; }

    }
}
