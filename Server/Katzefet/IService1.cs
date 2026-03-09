using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Katzefet
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        CustomerList SelectAllCustomer();
        [OperationContract]
        Customer SelectByIDCustomer(int id);
        [OperationContract]
        void InsertCustomer(Customer customer);
        [OperationContract]
        void UpdateCustomer(Customer customer);
        [OperationContract]
        OrderList SelectAllOrder();
        [OperationContract]
        Order SelectByIDOrder(int id);
        [OperationContract]
        void InsertOrder(Order order);
        [OperationContract]
        void UpdateOrder(Order order);
        [OperationContract]
        void DeleteOrder(Order order);
        [OperationContract]
        OrderDetailList SelectAllOrderDetail();
        [OperationContract]
        OrderDetail SelectByIDOrderDetail(int id);
        [OperationContract]
        void InsertOrderDetail(OrderDetail orderDetail);
        [OperationContract]
        void UpdateOrderDetail(OrderDetail orderDetail);
        [OperationContract]
        void DeleteOrderDetail(OrderDetail orderDetail);
        [OperationContract]
        ProductList SelectAllProduct();
        [OperationContract]
        Product SelectByIDProduct(int id);
        [OperationContract]
        void InsertProduct(Product product);
        [OperationContract]
        void UpdateProduct(Product product);
        [OperationContract]
        void DeleteProduct(Product product);
        [OperationContract]
        string FindCustomerByName (string name);



            // Use a data contract as illustrated in the sample below to add composite types to service operations.
            // You can add XSD files into the project. After building the project, you can directly use the data types defined there, with the namespace "Katzefet.ContractType".


        }
}
