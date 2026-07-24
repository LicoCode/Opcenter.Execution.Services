namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ProductFamily.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ProductFamilyMaint : NamedDataObjectMaint
    {
        public ProductFamilyChanges? ObjectChanges { get; set; }

        public ProductFamilyRef? ObjectToChange { get; set; }

    }
}
