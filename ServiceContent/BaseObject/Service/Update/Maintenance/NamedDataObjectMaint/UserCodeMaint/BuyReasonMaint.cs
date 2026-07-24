namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for BuyReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BuyReasonMaint : UserCodeMaint
    {
        public BuyReasonChanges? ObjectChanges { get; set; }

        public BuyReasonRef? ObjectToChange { get; set; }

    }
}
