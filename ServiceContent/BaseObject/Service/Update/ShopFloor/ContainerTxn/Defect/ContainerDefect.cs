namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Provides a mechanism to record container defects that do not immediately result in removal or scrap.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerDefect : Defect
    {
        public ICollection<ContainerDefectDetail>? ServiceDetails { get; set; }

    }
}
