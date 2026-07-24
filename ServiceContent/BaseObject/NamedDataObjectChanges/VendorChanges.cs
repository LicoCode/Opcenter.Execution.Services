namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Vendors sell us products that we use to make our products.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class VendorChanges : NamedDataObjectChanges
    {
        public ICollection<VendorItemChanges>? VendorItems { get; set; }

    }
}
