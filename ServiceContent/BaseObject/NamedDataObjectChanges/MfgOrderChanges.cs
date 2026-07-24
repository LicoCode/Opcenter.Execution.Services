namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for MfgOrder.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class MfgOrderChanges : NamedDataObjectChanges
    {
        public ERPRouteRef? ERPRoute { get; set; }

        public ICollection<MfgOrderMaterialListItmChanges>? MaterialList { get; set; }

        public OrderStatusRef? OrderStatus { get; set; }

        public OrderTypeRef? OrderType { get; set; }

        public DateTime? PlannedCompletionDate { get; set; }

        public DateTime? PlannedStartDate { get; set; }

        public PriorityCodeRef? Priority { get; set; }

        public ProductRef? Product { get; set; }

        public double? Qty { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public UOMRef? UOM { get; set; }

    }
}
