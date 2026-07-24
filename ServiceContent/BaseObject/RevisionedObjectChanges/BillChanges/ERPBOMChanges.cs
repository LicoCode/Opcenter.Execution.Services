namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material (BOM) defines the materials needed to produce a specific product.  An ERP BOM references steps in an ERP route instead of referencing steps in an InSite workflow.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ERPBOMChanges : BillChanges
    {
        public ICollection<BOMMaterialListItemChanges>? MaterialList { get; set; }

    }
}
