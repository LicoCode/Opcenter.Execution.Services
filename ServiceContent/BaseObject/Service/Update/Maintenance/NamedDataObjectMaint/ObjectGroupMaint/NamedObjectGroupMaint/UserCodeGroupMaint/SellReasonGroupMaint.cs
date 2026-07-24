namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sell reason group maint
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class SellReasonGroupMaint : UserCodeGroupMaint
    {
        public SellReasonGroupChanges? ObjectChanges { get; set; }

        public SellReasonGroupRef? ObjectToChange { get; set; }

    }
}
