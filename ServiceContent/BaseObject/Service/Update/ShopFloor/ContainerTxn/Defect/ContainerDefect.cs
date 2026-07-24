namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Provides a mechanism to record container defects that do not immediately result in removal or scrap.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContainerDefect : Defect
    {
        public ICollection<ContainerDefectDetail>? ServiceDetails { get; set; }

    }
}
