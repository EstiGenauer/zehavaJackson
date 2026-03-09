using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    [DataContract]
    public class OrderDetail:BaseEntity
    {
        //[DataMember]
        private int orderNumber;
        [DataMember]
        public int OrderNumber
        {
            get { return orderNumber; }
            set { orderNumber = value; }
        }
        //[DataMember]
        private int productNumber;
        [DataMember]
        public int ProductNumber
        {
            get { return productNumber; }
            set { productNumber = value; }
        }
        //[DataMember]
        private int amount;
        [DataMember]
        public int Amount
        {
            get { return amount; }
            set { amount = value; }
        }


    }
}
