using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;

namespace ViewModel
{
    public class ProductDB : BaseDB
    {
        public ProductList SelectAll()
        {
            command.CommandText = "SELECT * FROM Product";
            ProductList ProductL = new ProductList(base.Select());
            return ProductL;
        }
        public override BaseEntity CreateModel(BaseEntity be)
        {
            Product p = be as Product;
            p.Id = (int)reader["Id"];
            p.Description = reader["Description"].ToString();
            p.Photo = reader["Photo"].ToString();
            p.CategoryName = reader["CategoryName"].ToString();
            p.Price = (int)reader["Price"];
            p.Size = reader["Size"].ToString();
            return p;
        }
        public override BaseEntity NewEntity()
        {
            return new Product() as BaseEntity;
        }
        public Product SelectByID(int id)
        {
            command.CommandText = "SELECT * FROM Product WHERE Product.Id = " + id + "";
            ProductList ProductL = new ProductList(base.Select());
            if (ProductL.Count > 0)
                return ProductL[0];
            return null;
        }
        public void Insert(Product product)
        {
            string sqlStr = String.Format("INSERT INTO Product (  ProductName, Discription, Photo, CategoryName) " + " values(N'{0}',N'{1}',N'{2}',{3},N'{4}',N'{5}',N'{6}')", product.ProductName, product.Description, product.Photo, product.CategoryName, product.Price, product.Size  );
            base.SaveChanges(sqlStr);
        }

        
        public void Update(Product product)
        {
            string s1 = "UPDATE Product SET Product.ProductName = N'" + product.ProductName + "', Product.Description =N'" + product.Description + "', Product.Photo = N'" + product.Photo + "', Product.CategoryName =" + product.CategoryName + "', Product.Prise =N'" + product.Price + "', Product.Size =N'" + product.Size + ") ";
            base.SaveChanges(s1);
        }
        public void Delete(Product product)
        {
            string sqlText = "DELETE FROM Product WHERE  Id=" + product.Id + "";
            base.SaveChanges(sqlText);
        }
    }
}
