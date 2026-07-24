namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Named Subentity
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class NamedSubentity : Subentity
    {
        public string? Name { get; set; }

        public string? ParentId { get; set; }

        public NamedSubentity(string Name){ this.Name = Name; }
    }
}
