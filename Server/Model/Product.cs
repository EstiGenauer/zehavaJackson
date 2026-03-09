using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    [DataContract]
    public class Product:BaseEntity
    {
        //[DataMember]
        private string productName;
        [DataMember]
        public string ProductName
        {
            get { return productName; }
            set { productName = value; }
        }
        //[DataMember]
        private string description;
        [DataMember]
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        //[DataMember]
        private string photo;
        [DataMember]
        public string Photo
        {
            get { return photo; }
            set { photo = value; }
        }
        //[DataMember]
        private string categoryName;
        [DataMember]
        public string CategoryName
        {
            get { return categoryName; }
            set { categoryName = value; }
        }
        //[DataMember]
        private int price;
        [DataMember]
        public int Price
        {
            get { return price; }
            set { price = value; }
        }
        //[DataMember]
        private string size;
        [DataMember]
        public string Size
        {
            get { return size; }
            set { size = value; }
        }



    }
}
