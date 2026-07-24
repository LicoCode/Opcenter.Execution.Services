namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Provides a service that allows changing the value of all container, container detail and current status attributes allowed to be updated.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerMaintDetail : ChgContainerAttrDetail
    {
        public CustomerRef? Customer { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public FactoryRef? Factory { get; set; }

        public ContainerLevelRef? Level { get; set; }

        public MfgOrderRef? MfgOrder { get; set; }

        public OwnerRef? Owner { get; set; }

        public ProductRef? Product { get; set; }

        public StartReasonRef? StartReason { get; set; }

        public UOMRef? UOM { get; set; }

    }
}
