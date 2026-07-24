namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Named Subentity Changes
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class NamedSubentityChanges : SubentityChanges
    {
        public string? Name { get; set; }

        public ExecuteActionEnum? ExecuteAction { get; set; }

    }
}
