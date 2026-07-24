namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description BaseObject
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class BaseObject
    {
        public int? ChangeCount { get; set; }

        /// <summary>
        /// 需要在 Camstar 侧清空的 dataField 名称列表。
        /// 提交时对每个名称调用 <c>csiDataField.setEmptyValue()</c>；
        /// <c>null</c> 属性仍表示「不改该字段」，与本列表配合使用。
        /// </summary>
        public IList<string>? ClearDataFields { get; set; }
    }
}
