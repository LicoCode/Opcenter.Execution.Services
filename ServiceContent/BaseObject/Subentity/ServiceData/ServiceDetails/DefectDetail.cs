namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Defect transaction detail.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class DefectDetail : ServiceDetails
    {
        public string? Comment { get; set; }

        public ContainerRef? Container { get; set; }

        public int? DefectCount { get; set; }

        public UserCodeRef? ReasonCode { get; set; }

    }
}
