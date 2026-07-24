namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintains a Vendor CDO.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class VendorMaint : NamedDataObjectMaint
    {
        public VendorChanges? ObjectChanges { get; set; }

        public VendorRef? ObjectToChange { get; set; }

    }
}
