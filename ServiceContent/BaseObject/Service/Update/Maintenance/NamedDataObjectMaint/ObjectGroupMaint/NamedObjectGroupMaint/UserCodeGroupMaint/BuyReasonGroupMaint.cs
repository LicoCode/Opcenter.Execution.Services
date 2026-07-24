namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Buy reason group
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BuyReasonGroupMaint : UserCodeGroupMaint
    {
        public BuyReasonGroupChanges? ObjectChanges { get; set; }

        public BuyReasonGroupRef? ObjectToChange { get; set; }

    }
}
