using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public abstract class BaseEntity
    {
		[DataMember]
		private int id;
		
		[DataMember]
		public int Id
		{
			get { return id; }
			set { id = value; }
		}

	}
}
