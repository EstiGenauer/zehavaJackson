
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;

namespace ViewModel
{
    public class OrderDetailDB :BaseDB
    {
        public OrderDetailList SelectAll()
        {
            command.CommandText = "SELECT * FROM OrderDetail";
            OrderDetailList OrderDetailL = new OrderDetailList(base.Select());
            return OrderDetailL;
        }
        public override BaseEntity CreateModel(BaseEntity be)
        {
            OrderDetail od = be as OrderDetail;
            od.Id = (int)reader["Id"];
            od.OrderNumber = (int)reader["OrderNumber"];
            od.ProductNumber = (int)reader["ProductNumber"];
            od.Amount = (int)reader["Amount"];
            return od;
        }
        public override BaseEntity NewEntity()
        {
            return new OrderDetail() as BaseEntity;
        }
        public OrderDetail SelectByID(int id)
        {
            command.CommandText = "SELECT * FROM OrderDetail WHERE OrderDetail.Id = " + id + "";
            OrderDetailList OrderDetailL = new OrderDetailList(base.Select());
            if (OrderDetailL.Count > 0)
                return OrderDetailL[0];
            return null;
        }
        public void Insert(OrderDetail orderDetail)

        {
            string text = string.Format("INSERT into OrderDetail (OrderNumber, ProductNumber, Amount) values " + " (N'{0}' ,N'{1}',N'{2}'))",
                orderDetail.OrderNumber, orderDetail.ProductNumber, orderDetail.Amount);
            orderDetail.Id = LastId;
            base.SaveChanges(text);
        }


        public void Update(OrderDetail orderDetail)
        {
            string s1 = "UPDATE OrderDetail set OrderNumber=N'" + orderDetail.OrderNumber + "'ProductNumber = N'" + orderDetail.ProductNumber + "'Amount = N'" + orderDetail.Amount + "' WHERE Id=" + orderDetail.Id;
            base.SaveChanges(s1);
        }
        public void Delete(OrderDetail orderDetail)
        {
            string sqlText = "DELETE FROM Order WHERE  Id=" + orderDetail.Id + "";
            base.SaveChanges(sqlText);
        }
    }
}
