using E_Commerce_BackendApi.Data.Models;

namespace E_Commerce_BackendApi.DtoModels
{
    public class Dtoorder
    {
        public ICollection<DtoOrderItems> Items { get; set; }
        public ICollection<TrackingDetails> trackings{ get; set; }

    }

    public class DtoOrderItems
    {
        public int Quntity { get; set; }
        public decimal price { get; set; }
        public int ProductId { get; set; }
    }
    public class TrackingDetails
    {
        public string Status { get; set; }
        public int OrderId { get; set; }

    }
}
