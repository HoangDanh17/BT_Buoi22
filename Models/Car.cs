public class Car
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; }
    public string Icon { get; set; } = string.Empty;
    public string Description { get; set; }
    public Car() { }
    public Car(string name, decimal price, string image, string icon, string desc)
    {
        Name = name;
        Price = price;
        ImageUrl = image;
        Icon = icon;
        Description = desc;
    }

}