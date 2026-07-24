namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintains a Vendor CDO.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class VendorMaint : NamedDataObjectMaint
    {
        public VendorChanges? ObjectChanges { get; set; }

        public VendorRef? ObjectToChange { get; set; }

    }
}
