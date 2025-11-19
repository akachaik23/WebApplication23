using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories;

public interface IProductRepository
{
    Product AddProduct(Product product);
    bool DeleteProduct(int id);
    List<Product> GetProduct(int id);
    List<Product> GetProducts();
    void UpdateProduct(Product product);

    //void UpdateProduct(Product product);
}
