namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintenance service.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class Maintenance : Update
    {
        public string? SyncName { get; set; }

    }
}
