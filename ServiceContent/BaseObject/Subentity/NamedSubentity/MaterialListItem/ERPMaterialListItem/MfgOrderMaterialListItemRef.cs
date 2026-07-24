namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Represents a particular material that is required to complete a given manufacturing or assembly step, as defined by the ERP RouteStep refenced in the current WorkflowStep of the container.  The necessary quantities or proportions of the item are specified as are the appropriate units of measure.  This particular type of material list item is used on Mfg orders, and was created so that MfgOrder component lists could be stored in a separate table from BOM or Container component lists.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class MfgOrderMaterialListItemRef : ERPMaterialListItemRef
    {
        public MfgOrderMaterialListItemRef(string Name) : base(Name){}
    }
}
