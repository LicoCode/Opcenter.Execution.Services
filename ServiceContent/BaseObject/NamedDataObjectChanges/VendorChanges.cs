namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Vendors sell us products that we use to make our products.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class VendorChanges : NamedDataObjectChanges
    {
        public ICollection<VendorItemChanges>? VendorItems { get; set; }

    }
}
