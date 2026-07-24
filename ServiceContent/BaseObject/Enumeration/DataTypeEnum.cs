namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Insite data type enumeration.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public enum DataTypeEnum
    {
        Boolean = 7,
        Decimal = 9,
        Fixed = 3,
        Float = 2,
        Integer = 1,
        Object = 5,
        String = 4,
        Timestamp = 6,
    }
}
