using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using ViewModel;

namespace Katzefet
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class Service1 : IService1
    {
           public void DeleteOrder(Order order)
           {
            new OrderDB().Delete(order);
           }

        public void DeleteOrderDetail(OrderDetail orderDetail)
        {
            new OrderDetailDB().Delete(orderDetail);
        }

        public void DeleteProduct(Product product)
        {
            new ProductDB().Delete(product);
        }

        public void InsertCustomer(Customer customer)
        {
            new CustomerDB().Insert(customer);
        }

        public void InsertOrder(Order order)
        {
            new OrderDB().Insert(order);
        }

        public void InsertOrderDetail(OrderDetail orderDetail)
        {
            new OrderDetailDB().Insert(orderDetail);
        }

        public void InsertProduct(Product product)
        {
            new ProductDB().Insert(product);
        }

        public CustomerList SelectAllCustomer()
        {
           return new CustomerDB().SelectAll();
        }

        public OrderList SelectAllOrder()
        {
           return new OrderDB().SelectAll();
        }

        public OrderDetailList SelectAllOrderDetail()
        {
            return new OrderDetailDB().SelectAll();
        }

        public ProductList SelectAllProduct()
        {
            return new ProductDB().SelectAll();
        }

        public Customer SelectByIDCustomer(int id)
        {
            return new CustomerDB().SelectByID(id);
        }
        public string FindCustomerByName (string name)
        {
            List<Customer> listc = new List<Customer>();
            foreach(var x in listc)
                if (x.UserName == name)
             return x.Password;
                    return "0";
        }

        public Order SelectByIDOrder(int id)
        {
            return new OrderDB().SelectByID(id);
        }

        public OrderDetail SelectByIDOrderDetail(int id)
        {
            return new OrderDetailDB().SelectByID(id);
        }

        public Product SelectByIDProduct(int id)
        {
            return new ProductDB().SelectByID(id);
        }

        public void UpdateCustomer(Customer customer)
        {
            new CustomerDB().Update(customer);
        }

        public void UpdateOrder(Order order)
        {
            new OrderDB().Update(order);
        }

        public void UpdateOrderDetail(OrderDetail orderDetail)
        {
            new OrderDetailDB().Update(orderDetail);
        }

        public void UpdateProduct(Product product)
        {
            new ProductDB().Update(product);
        }
    }
}
