namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sell Reason Group Changes
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class SellReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<SellReasonRef>? Entries { get; set; }

        public ICollection<SellReasonGroupRef>? Groups { get; set; }

    }
}
