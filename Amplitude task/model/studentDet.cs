namespace Amplitude_task.model
{
    public class studentDet_
    {
        public long STD_det_id { get; set; }

        public long STD_ID { get; set; }
        public string ACD_Term { get; set; }
        public string Subject { get; set; }
        public decimal Marks { get; set; }
        public decimal MarksOutOf { get; set; }


        public studentMast Student { get; set; }
    }
}
