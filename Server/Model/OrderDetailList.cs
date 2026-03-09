using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class OrderDetailList : List<OrderDetail>
    {
        public OrderDetailList() { }

        public OrderDetailList(IEnumerable<OrderDetail> list) : base(list) { }

        public OrderDetailList(IEnumerable<BaseEntity> list) : base(list.Cast<OrderDetail>().ToList()) { }
    }
}
