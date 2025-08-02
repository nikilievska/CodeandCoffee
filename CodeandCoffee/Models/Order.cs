namespace CodeandCoffee.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CoffeeId { get; set; }
        public string SelectedSugarType { get; set; }
        public int SugarQuantity { get; set; }
        public DateTime OrderTime { get; set; }

        public Coffee Coffee { get; set; }
    }
}
