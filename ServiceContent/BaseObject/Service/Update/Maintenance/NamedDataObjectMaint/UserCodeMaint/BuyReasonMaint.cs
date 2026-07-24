namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for BuyReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BuyReasonMaint : UserCodeMaint
    {
        public BuyReasonChanges? ObjectChanges { get; set; }

        public BuyReasonRef? ObjectToChange { get; set; }

    }
}
