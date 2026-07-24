namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Container describes a discrete unit of work or a discrete quantity of material (i.e., batch of material, a serialized component or serialized piece of material, a uniquely identified package or vessel that contains product, etc.)  A Container can include quantity information (weight, count, etc.) directly, or it can include a grouping of other containers (child containers).
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerRef : BaseObject
    {
        public string? Name { get; set; }

        public ContainerRef(string Name){ this.Name = Name; }
    }
}
