namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Factory modeling objects that can be uniquely identified by name.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class NamedDataObject : BaseObject
    {
        public string? Name { get; set; }

        public NamedDataObject(string Name){ this.Name = Name; }
    }
}
