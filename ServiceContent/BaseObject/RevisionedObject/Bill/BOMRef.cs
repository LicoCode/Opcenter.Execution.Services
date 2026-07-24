namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material defines the materials needed to produce a specific product.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BOMRef : BillRef
    {
        public BOMRef(string Name, string Revision) : base(Name, Revision){}
        public BOMRef(string Name) : base(Name){}
    }
}
