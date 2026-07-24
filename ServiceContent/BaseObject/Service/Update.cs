namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that change attributes of objects and/or write out history information.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class Update : Service
    {
        public FactoryRef? Factory { get; set; }

    }
}
