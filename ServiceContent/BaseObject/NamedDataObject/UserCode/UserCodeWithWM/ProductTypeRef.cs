namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Product Type Codes are used to differentiate between types of product such as WIP, Raw Material, Finished Goods, etc.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ProductTypeRef : UserCodeWithWMRef
    {
        public ProductTypeRef(string Name) : base(Name){}
    }
}
