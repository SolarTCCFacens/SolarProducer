namespace SolarProducer.DTOS
{
    public class PowerDataDTO
    {
        public PowerDataDTO() { }

        public double Voltage { get; set; }
        public double Current { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
