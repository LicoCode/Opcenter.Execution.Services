namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Represents, depending on context, an item or product that is required to complete a given manufacturing or assembly operation. The necessary quantities or proportions of the item are specified as are the appropriate units of measure.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class MaterialListItemRef : NamedSubentity
    {
        public MaterialListItemRef(string Name) : base(Name){}
    }
}
