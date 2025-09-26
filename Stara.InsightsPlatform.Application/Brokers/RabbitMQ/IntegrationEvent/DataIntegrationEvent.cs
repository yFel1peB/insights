namespace Sequor.Events
{
    public class DataIntegrationEvent
    {
        public string CodigoRastreabilidade { get; set; }
        public Guid Id { get; set; }
        public DateTime CreationDate { get; set; }
    }
}