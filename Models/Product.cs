namespace RiceCookerDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Image { get; set; } = "";
        public decimal Price { get; set; }

        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product{ Id=1, Name="Nồi cơm điện Nagakawa NAG0102", Image="/images/products/nagakawa.jpg", Price=2500000 },
                new Product{ Id=2, Name="Nồi cơm điện Sharp KS-R231STV", Image="/images/products/sharp.jpg", Price=1800000 },
                new Product{ Id=3, Name="Nồi cơm điện Panasonic SR-DE183WRA", Image="/images/products/panasonic.jpg", Price=2200000 },
                new Product{ Id=4, Name="Nồi cơm điện Toshiba RC-18NMF", Image="/images/products/toshiba.jpg", Price=2700000 },
            };
        }
    }
}
