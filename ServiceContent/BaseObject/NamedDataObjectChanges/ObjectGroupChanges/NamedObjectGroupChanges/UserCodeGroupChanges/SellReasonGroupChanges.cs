namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sell Reason Group Changes
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class SellReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<SellReasonRef>? Entries { get; set; }

        public ICollection<SellReasonGroupRef>? Groups { get; set; }

    }
}
