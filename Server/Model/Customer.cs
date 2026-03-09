using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    [DataContract]
    public class Customer: BaseEntity
    {
        //[DataMember]
        private string userName;
        [DataMember]
        public string UserName
		{
			get { return userName; }
			set { userName = value; }
		}
        //[DataMember]
        private string passWord;
        [DataMember]
        public string Password
		{
			get { return passWord; }
			set { passWord = value; }
		}
        //[DataMember]
        private string phone;
        [DataMember]
        public string Phone
		{
			get { return phone; }
			set { phone = value; }
		}
        //[DataMember]
        private string street;
        [DataMember]
        public string Street
		{
			get { return street; }
			set { street = value; }
		}
        //[DataMember]
        private string cityCode;
        [DataMember]
        public string CityCode
		{
			get { return cityCode; }
			set { cityCode = value; }
		}
        //[DataMember]
        private int houseNumber;
        [DataMember]
        public int HouseNumber
		{
			get { return houseNumber; }
			set { houseNumber = value; }
		}
        //[DataMember]
        private bool isManager;
        [DataMember]
        public bool IsManager
		{
			get { return isManager; }
			set { isManager = value; }
		}





	}
}
