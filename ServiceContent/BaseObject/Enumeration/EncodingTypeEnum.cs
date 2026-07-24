namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Encoding methods of characters:1: UTF-16 LE2: UTF-16 BE3: UTF-84: ASCII
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public enum EncodingTypeEnum
    {
        ASCII = 4,
        UTF16BE = 2,
        UTF16LE = 1,
        UTF8 = 3,
    }
}
