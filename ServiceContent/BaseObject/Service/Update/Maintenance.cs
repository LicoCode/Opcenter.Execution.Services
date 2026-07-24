namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintenance service.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class Maintenance : Update
    {
        public string? SyncName { get; set; }

    }
}
