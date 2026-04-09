using System;
using System.Collections.Generic;

namespace Kindergarten11.Models
{
	[Serializable]
	public class DataContainer
	{
		public List<Child> Children { get; set; }
		public List<Group> Groups { get; set; }
		public List<Teacher> Teachers { get; set; }
	}
}