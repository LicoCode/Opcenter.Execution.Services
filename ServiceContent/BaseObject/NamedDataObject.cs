namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Factory modeling objects that can be uniquely identified by name.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class NamedDataObject : BaseObject
    {
        public string? Name { get; set; }

        public NamedDataObject(string Name){ this.Name = Name; }
    }
}
