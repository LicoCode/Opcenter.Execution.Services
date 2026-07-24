namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Named Subentity Changes
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class NamedSubentityChanges : SubentityChanges
    {
        public string? Name { get; set; }

        public ExecuteActionEnum? ExecuteAction { get; set; }

    }
}
