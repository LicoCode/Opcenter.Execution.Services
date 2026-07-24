namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Enterprise refers to the highest level in the factory definition. The Enterprise can represent the company itself, or a large division of the company. An Enterprise can contain one or more factories.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class EnterpriseRef : NamedDataObject
    {
        public EnterpriseRef(string Name) : base(Name){}
    }
}
