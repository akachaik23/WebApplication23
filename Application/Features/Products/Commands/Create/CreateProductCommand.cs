using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Products.Commands.Create;

public class CreateProductCommand : IRequest<Product>
{
    public CreateProductDto CreateProductDto { get; set; } = new CreateProductDto();
}

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Price { get; set; }
}

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Product>
{
    private readonly IProductRepository _productRepository;

    public CreateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.CreateProductDto.Name,
            Description = request.CreateProductDto.Description,
            Price = request.CreateProductDto.Price
        };

        var createdProduct = _productRepository.AddProduct(product);

        return Task.FromResult(createdProduct);
    }
}
