namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The component issue control type.1 - Container is tracked in InSite at the serial level2 - Container is tracked in InSite at the bulk level3 - Container is not tracked in InSite ... quantity and lot is recorded4 - non lot controlled ( floor stock ) location is recorded no container5 - recording quantities but not container or location6 - issue quantities are displayed but not recorded
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public enum IssueControlEnum
    {
        Bulk = 2,
        CommentOnly = 6,
        LotAndStockPoint = 3,
        NoTracking = 5,
        Serialized = 1,
        StockPointOnly = 4,
    }
}
