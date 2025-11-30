
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

namespace SemanticKernelApp.plugin
{
    public class ProductPlugin
    {
        readonly AppDbContext db = new();


        [KernelFunction("get_all_products")]
        [Description(
        "Retorna uma lista de produtos cadastrados no banco de dados. " +
        "Use esta função apenas quando o usuário pedir para ver, listar, buscar ou consultar produtos. "
        )]
        public async Task<List<ProductModel>> GetProduct()
        {
            var products =  await db.Product.ToListAsync();

            return products;
        }



        [KernelFunction("add_product")]
        [Description(
            "Adiciona um novo produto ao banco de dados. " +
            "Use esta função SOMENTE quando o usuário pedir claramente para criar, registrar ou adicionar um produto. " +
            "Não use esta função para cumprimentos, conversas gerais ou perguntas que não envolvam produtos."
        )]
        public async Task<string> AddProduct(
            string name, string category, 
            double price, int stock
        )
        {
            var product = new ProductModel{
                name=name,
                category=category,
                price=price,
                stock=stock
            };
            
            db.Add(product);
            await db.SaveChangesAsync();

            return $"Product {product.name} added Succefully";
        }


        [KernelFunction("update_product")]
        [Description(
            "Atualiza um produto existente. Use esta função apenas quando o usuário pedir explicitamente para atualizar um produto."+
            " Não use esta função para cumprimentos," +
            " conversas gerais ou dúvidas que não envolvem produtos."
        )]
        public async Task<ProductModel> UpdateProduct(
            int id, string? newName, 
            string? newCategory, string? newPrice,
            string? newStock
        )
        {
            var getProduct = await db.Product.FindAsync(id);

            if (getProduct == null)
            {
                throw new Exception("Product not found!");
            }


            if (!string.IsNullOrWhiteSpace(newName))
            {
                getProduct.name = newName;
            }
            
            if (!string.IsNullOrWhiteSpace(newCategory))
            {
                getProduct.category = newCategory;
            }
            
            if (double.TryParse(newPrice, out double price))
            {
                getProduct.price = price;
            }
            
            if (int.TryParse(newStock, out int stock))
            {
                getProduct.stock = stock;
            }
            
            await db.SaveChangesAsync();

            return getProduct;

        }

        [KernelFunction("delete_product")]
        [Description(
            "Remove um produto do banco de dados tentando pelo nome e caso nao ache tente pelo ID. " +
            "Use esta função SOMENTE quando o usuário pedir claramente para excluir, apagar ou remover um produto. " +
            "Não utilize esta função para conversas, saudações ou outras perguntas que não envolvam produtos."
        )]
        public async Task<string> RemoveProduct(
            string? id = null,
            string? name = null
        )
        {
            ProductModel product = null;

            if(!string.IsNullOrWhiteSpace(name))
            {
                product = await db.Product
                .FirstOrDefaultAsync( p => p.name.ToLower() == name.ToLower());
            } 
            else
            {
                var _id = int.Parse(id);
                product = await db.Product.FindAsync(_id);
            }


            
            if (product == null)
            {
                throw new Exception("Product not found!");    
            }
            db.Product.Remove(product);

            await db.SaveChangesAsync();

            return $"Product {product.name} deleted Succefully";
        }


    }

}