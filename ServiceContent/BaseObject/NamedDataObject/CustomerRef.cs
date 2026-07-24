namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Customer refers to a company that receives goods and services. A Customer definition typically refers to a company other than your own, but it can also be used for a factory or department that requires goods and services from another factory or department within the enterprise.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class CustomerRef : NamedDataObject
    {
        public CustomerRef(string Name) : base(Name){}
    }
}
