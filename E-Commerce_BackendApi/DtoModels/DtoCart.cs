namespace E_Commerce_BackendApi.DtoModels
{
    public class DtoCart
    {
      
       
        public ICollection<DtoProductCart> dtoProductCarts { get; set; }
    }
    public class DtoProductCart
    {
        public int ProductId { get; set; }

        
        public int Quntity { get; set; }
    }
}
