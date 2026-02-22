namespace StoreApp.Application.CQRS.Products.Command.Response;

class UpdateProductCommandResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int CategoryId { get; set; }
}
