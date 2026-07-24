namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description StartDetails describes the attributes of the container about to be started.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class StartDetails : ServiceDetails
    {
        public bool? AutoNumber { get; set; }

        public string? ContainerName { get; set; }

        public ContainerLevelRef? Level { get; set; }

        public MfgOrderRef? MfgOrder { get; set; }

        public OwnerRef? Owner { get; set; }

        public ProductRef? Product { get; set; }

        public double? Qty { get; set; }

        public StartReasonRef? StartReason { get; set; }

        public UOMRef? UOM { get; set; }

    }
}
