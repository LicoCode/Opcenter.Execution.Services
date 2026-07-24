namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Product Type Codes are used to differentiate between types of product such as WIP, Raw Material, Finished Goods, etc.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ProductTypeRef : UserCodeWithWMRef
    {
        public ProductTypeRef(string Name) : base(Name){}
    }
}
