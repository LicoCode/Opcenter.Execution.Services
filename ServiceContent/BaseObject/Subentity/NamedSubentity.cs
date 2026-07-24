namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Named Subentity
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class NamedSubentity : Subentity
    {
        public string? Name { get; set; }

        public string? ParentId { get; set; }

        public NamedSubentity(string Name){ this.Name = Name; }
    }
}
