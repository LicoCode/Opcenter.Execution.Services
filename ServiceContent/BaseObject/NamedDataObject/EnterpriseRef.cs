namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Enterprise refers to the highest level in the factory definition. The Enterprise can represent the company itself, or a large division of the company. An Enterprise can contain one or more factories.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class EnterpriseRef : NamedDataObject
    {
        public EnterpriseRef(string Name) : base(Name){}
    }
}
