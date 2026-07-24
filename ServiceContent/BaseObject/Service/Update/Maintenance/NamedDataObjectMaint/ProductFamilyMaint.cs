namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ProductFamily.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ProductFamilyMaint : NamedDataObjectMaint
    {
        public ProductFamilyChanges? ObjectChanges { get; set; }

        public ProductFamilyRef? ObjectToChange { get; set; }

    }
}
