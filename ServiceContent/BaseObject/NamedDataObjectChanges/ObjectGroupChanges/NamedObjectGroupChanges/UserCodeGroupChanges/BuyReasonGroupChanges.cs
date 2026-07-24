namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Buy reason group
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BuyReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<BuyReasonRef>? Entries { get; set; }

        public ICollection<BuyReasonGroupRef>? Groups { get; set; }

    }
}
