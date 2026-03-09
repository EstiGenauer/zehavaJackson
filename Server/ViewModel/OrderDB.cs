using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;


namespace ViewModel
{
    public class OrderDB :  BaseDB
    {
        public OrderList SelectAll()
        {
            command.CommandText = "SELECT * FROM Order";
            OrderList OrderL = new OrderList(base.Select());
            return OrderL;
        }
        public override BaseEntity CreateModel(BaseEntity be)
        {
            Order o = be as Order;
            o.Id = (int)reader["Id"];
            o.CustomerNumber = (int)reader["CustomerNumber"];
            o.TotalPrice = (int)reader["TotalPrice"];
            o.CardNumber = reader["CardNumber"].ToString();
            o.Expiration = Convert.ToDateTime(reader["Expiration"]);
            o.ThreeDigets = (int)reader["ThreeDigets"];
            o.ArrivalTime = Convert.ToDateTime(reader["ArrivalTime"]);
            //check if its ok that i made up my arrival time to be datetime because it wouldnt let me write rowversion
            //(changes should be made here and in model order.cs)


            return o;
        }
        public override BaseEntity NewEntity()
        {
            return new Order() as BaseEntity;
        }
        public Order SelectByID(int id)
        {
            command.CommandText = "SELECT * FROM Order WHERE Order.Id = " + id + "";
            OrderList OrderL = new OrderList(base.Select());
            if (OrderL.Count > 0)
                return OrderL[0];
            return null;
        }
        public void Insert(Order order)

        {
            string text = string.Format("INSERT into Order (CustomerNumber, TotalPrice, CardNumber, Expiration, ThreeDigets, ArrivalTime) values " + " (N'{0}' ,N'{1}',N'{2}',{3},N'{4}',N'{5}'))",
                order.CustomerNumber, order.TotalPrice, order.CardNumber, order.Expiration, order.ThreeDigets, order.ArrivalTime);
            order.Id = LastId;
            base.SaveChanges(text);
        }


        public void Update(Order order)
        {
            string s1 = "UPDATE Order set Order.CustomerNumber=N'" + order.CustomerNumber + "'Order.TotalPrice =N'" + order.TotalPrice + "',Order.CardNumber = N'" + order.CardNumber + "', Order.Expiration = N'" + order.Expiration + "', Order.ThreeDigets =" + order.ThreeDigets + "', Order.ArrivalTime =" + order.ArrivalTime + "' +) \"; WHERE Id=" + order.Id;
            base.SaveChanges(s1);
        }
        public void Delete(Order order)
        {
            string sqlText = "DELETE FROM Order WHERE  Id=" + order.Id + "";
            base.SaveChanges(sqlText);
        }

    }
}
