using System;
using System.ComponentModel;

namespace Kindergarten11.Models
{
	[Serializable]
	public class Child
	{
		[DisplayName("ID")]
		public int Id { get; set; }

		[DisplayName("Имя")]
		public string Name { get; set; }

		[DisplayName("Возраст")]
		public int Age { get; set; }

		[DisplayName("Родители")]
		public ParentInfo Parents { get; set; }

		[DisplayName("Адрес")]
		public AddressInfo Address { get; set; }
	}
}