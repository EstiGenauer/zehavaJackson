using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;

namespace ViewModel
{
    public class CustomerDB : BaseDB
    {
        public CustomerList SelectAll()
        {
            command.CommandText = "SELECT * FROM Customer";
            CustomerList CustomerL = new CustomerList(base.Select());
            return CustomerL;
        }
        public override BaseEntity CreateModel(BaseEntity be)
        {
            Customer c = be as Customer;
            c.Id = (int)reader["Id"];
            c.UserName = reader["UserName"].ToString();
            c.Password = reader["Password"].ToString();
            c.Phone = reader["Phone"].ToString();
            c.Street = reader["Street"].ToString();
            c.HouseNumber = (int)reader["HouseNumber"];
            c.IsManager = (bool)reader["IsManager"];
            return c;
        }
        public override BaseEntity NewEntity()
        {
            return new Customer() as BaseEntity;
        }
        public Customer SelectByID(int id)
        {
            command.CommandText = "SELECT * FROM Customer WHERE Customer.Id = " + id + "";
            CustomerList CustomerL = new CustomerList(base.Select());
            if (CustomerL.Count > 0)
                return CustomerL[0];
            return null;
        }
        public void Insert(Customer customer)

        {
            string text = string.Format("INSERT into Customer (UserName, Password, Phone, Street, CityCode, HouseNumber, IsManager) values " + " (N'{0}' ,N'{1}',N'{2}',{3},N'{4}',N'{5}', N'{6}'))",
                customer.UserName, customer.Password, customer.Phone, customer.Street, customer.CityCode, customer.HouseNumber, customer.IsManager);
            customer.Id = LastId;
            base.SaveChanges(text);
        }


        public void Update(Customer customer)
        {
            string s1 = "UPDATE Customer set UserName=N'" + customer.UserName + "' WHERE Id=" + customer.Id;
            base.SaveChanges(s1);
        }



    }
}
