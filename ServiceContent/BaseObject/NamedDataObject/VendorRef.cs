namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A vendor is a provider of goods and services. An example of these goods and services are components and subassemblies used to manufacture products, products purchased for resale, non-production materials,services such as resource and building maintenance and so on.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class VendorRef : NamedDataObject
    {
        public VendorRef(string Name) : base(Name){}
    }
}
