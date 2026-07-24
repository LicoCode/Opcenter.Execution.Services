namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Every Container has an associated Owner Code. The owner code is used as a grouping to separate Containers for inquiry and processing. Examples of Owner Code are "Manufacturing", "Engineering", "Prototypes", "SalesSamples", etc.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OwnerRef : UserCodeWithWMRef
    {
        public OwnerRef(string Name) : base(Name){}
    }
}
