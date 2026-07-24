namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material (BOM) defines the materials needed to produce a specific product.  An ERP BOM references steps in an ERP route instead of referencing steps in an InSite workflow.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ERPBOMRef : BillRef
    {
        public ERPBOMRef(string Name, string Revision) : base(Name, Revision){}
        public ERPBOMRef(string Name) : base(Name){}
    }
}
