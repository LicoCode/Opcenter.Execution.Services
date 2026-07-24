namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material defines the materials needed to produce a specific product.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BOMRef : BillRef
    {
        public BOMRef(string Name, string Revision) : base(Name, Revision){}
        public BOMRef(string Name) : base(Name){}
    }
}
