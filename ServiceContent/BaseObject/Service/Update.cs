namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that change attributes of objects and/or write out history information.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class Update : Service
    {
        public FactoryRef? Factory { get; set; }

    }
}
