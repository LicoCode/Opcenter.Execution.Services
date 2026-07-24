namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Only non-object data types
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public enum TrivialTypeEnum
    {
        Boolean = 7,
        Decimal = 9,
        Fixed = 3,
        Float = 2,
        Integer = 1,
        String = 4,
        Timestamp = 6,
    }
}
