namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Represents, depending on context, an item or product that is required to complete a given manufacturing or assembly operation. The necessary quantities or proportions of the item are specified as are the appropriate units of measure.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class MaterialListItemChanges : NamedSubentityChanges
    {
        public bool? AllowOverConsumption { get; set; }

        public bool? AllowUnderConsumption { get; set; }

        public bool? IsPhantom { get; set; }

        public IssueControlEnum? IssueControl { get; set; }

        public ProductRef? Product { get; set; }

        public double? Qty2Required { get; set; }

        public double? QtyRequired { get; set; }

        public UOMRef? UOM { get; set; }

    }
}
