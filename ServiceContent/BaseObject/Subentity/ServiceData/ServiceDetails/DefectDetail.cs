namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Defect transaction detail.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class DefectDetail : ServiceDetails
    {
        public string? Comment { get; set; }

        public ContainerRef? Container { get; set; }

        public int? DefectCount { get; set; }

        public UserCodeRef? ReasonCode { get; set; }

    }
}
