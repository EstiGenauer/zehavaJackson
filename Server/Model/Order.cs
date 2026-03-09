using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    [DataContract]
    public class Order:BaseEntity
    {
        //[DataMember]
        private int customerNumber;
        [DataMember]
        public int CustomerNumber
        {
			get { return customerNumber; }
			set { customerNumber = value; }
		}
        //[DataMember]
        private int totalPrice;
        [DataMember]
        public int TotalPrice
		{
			get { return totalPrice; }
			set { totalPrice = value; }
		}
        //[DataMember]
        private string cardNumber;
        [DataMember]
        public string CardNumber
		{
			get { return cardNumber; }
			set { cardNumber = value; }
		}
		private DateTime expiration;
        [DataMember]
        public DateTime Expiration
        {
			get { return expiration; }
			set { expiration = value; }
		}
		private int threedigets;
        [DataMember]
        public int ThreeDigets
        {
			get { return threedigets; }
			set { threedigets = value; }
		}
		private DateTime arrivaltime;

		public DateTime ArrivalTime
        {
			get { return arrivaltime; }
			set { arrivaltime = value; }
		}




	}
}
