namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description GetMaintenanceStatuses
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class GetMaintenanceStatuses : Inquiry
    {
        public bool? NoState { get; set; }

        public bool? PastDue { get; set; }

        public ResourceRef? Resource { get; set; }

        public bool? WithinTolerance { get; set; }

        public bool? WithinWarning { get; set; }

    }
}
