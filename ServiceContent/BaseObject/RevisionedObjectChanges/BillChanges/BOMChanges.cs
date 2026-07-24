namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material defines the materials needed to produce a specific product.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BOMChanges : BillChanges
    {
        public ICollection<ProductMaterialListItemChanges>? MaterialList { get; set; }

    }
}
