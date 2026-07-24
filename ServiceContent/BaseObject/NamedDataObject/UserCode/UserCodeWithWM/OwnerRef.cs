namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Every Container has an associated Owner Code. The owner code is used as a grouping to separate Containers for inquiry and processing. Examples of Owner Code are "Manufacturing", "Engineering", "Prototypes", "SalesSamples", etc.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class OwnerRef : UserCodeWithWMRef
    {
        public OwnerRef(string Name) : base(Name){}
    }
}
