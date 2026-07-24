namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Execute an arbitrary business rule / script via ExecuteAny.
    ///    @author lichong
    public class ExecuteAny: Update
    {
        public BusinessRuleRef? ExecuteBusinessRule { get; set; }

        public string? InputData { get; set; }

        public string? OutputData { get; set; }

        public string? Script { get; set; }

        public string? ServiceName { get; set; }

    }
}
