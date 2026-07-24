namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Data Point Collection data type:1	Integer4	String6	TimeStamp7	Boolean9	Decimal
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public enum DataPointCollectionTypeEnum
    {
        Boolean = 7,
        Decimal = 9,
        Integer = 1,
        String = 4,
        Timestamp = 6,
    }
}
