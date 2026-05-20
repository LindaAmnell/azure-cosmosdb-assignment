using Newtonsoft.Json;

namespace mini_api.Data.Entities
{
    public class Customer
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;
        public string Titile { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public SalesPerson SalesPerson { get; set; } = new();



    }
}
