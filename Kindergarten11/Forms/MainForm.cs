using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using Kindergarten11.Forms;
using Kindergarten11.Models;
using Newtonsoft.Json;

namespace Kindergarten11
{
	public partial class MainForm : Form
	{
		private DataContainer data = new DataContainer();

		public MainForm()
		{
			InitializeComponent();
			dataGridView1.RowHeadersVisible = false;
			LoadTestData();
			UpdateTree();
		}

		private void LoadTestData()
		{
			data.Children = new List<Child>
			{
				new Child { Id = 1, Name = "Петр Сидоров", Age = 4,
					Parents = new ParentInfo { MotherName = "Ольга", FatherName = "Иван" },
					Address = new AddressInfo { City = "Москва", Street = "Восточная", HouseNumber = "52" } },
				new Child { Id = 2, Name = "Мария Козлова", Age = 5,
					Parents = new ParentInfo { MotherName = "Наталья", FatherName = "Дмитрий" },
					Address = new AddressInfo { City = "Москва", Street = "Речная", HouseNumber = "67" } }
			};

			data.Groups = new List<Group>
			{
				new Group { Id = 1, Name = "Подготовительная группа", ChildCount = 21,
					ScheduleInfo = new ScheduleInfo { TeacherName = "Мария Иванова", RoomNumber = "201" },
					Location = new LocationInfo { Building = "А", Floor = "1", Wing = "Левое" } },
				new Group { Id = 2, Name = "Средняя группа", ChildCount = 20,
					ScheduleInfo = new ScheduleInfo { TeacherName = "Ольга Смирнова", RoomNumber = "102" },
					Location = new LocationInfo { Building = "Б", Floor = "3", Wing = "Центральное" } }
			};

			data.Teachers = new List<Teacher>
			{
				new Teacher { Id = 1, Name = "Елена Петрова", Age = 37,
					Contact = new ContactInfo { Phone = "89161234567", Email = "svetelena@kindergarten.ru" },
					Work = new WorkInfo { Experience = "12 лет", Education = "Высшее", Category = "Высшая" } }
			};
		}

		private void UpdateTree()
		{
			treeView1.Nodes.Clear();
			treeView1.Nodes.Add("Дети (" + data.Children.Count + ")");
			treeView1.Nodes.Add("Группы (" + data.Groups.Count + ")");
			treeView1.Nodes.Add("Воспитатели (" + data.Teachers.Count + ")");
			treeView1.ExpandAll();
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
			var text = e.Node.Text;

			if (text.StartsWith("Дети"))
			{
				dataGridView1.DataSource = null;
				dataGridView1.DataSource = data.Children;
			}
			else if (text.StartsWith("Группы"))
			{
				dataGridView1.DataSource = null;
				dataGridView1.DataSource = data.Groups;
			}
			else if (text.StartsWith("Воспитатели"))
			{
				dataGridView1.DataSource = null;
				dataGridView1.DataSource = data.Teachers;
			}
		}

		private void btnDetail_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
			{
				var item = dataGridView1.CurrentRow.DataBoundItem;
				var detail = new DetailForm(item);
				detail.ShowDialog();
			}
			else
			{
				MessageBox.Show("Сначала выберите строку в таблице!", "Внимание",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}


		private void btnLoad_Click(object sender, EventArgs e)
		{
			var ofd = new OpenFileDialog();
			ofd.Filter = "Все файлы|*.xml;*.json|XML files|*.xml|JSON files|*.json";
			ofd.InitialDirectory = Application.StartupPath;

			if (ofd.ShowDialog() == DialogResult.OK)
			{
				var extension = Path.GetExtension(ofd.FileName).ToLower();

				try
				{
					if (extension == ".xml")
					{
						var serializer = new XmlSerializer(typeof(DataContainer));
						using (var fs = new FileStream(ofd.FileName, FileMode.Open))
						{
							data = (DataContainer)serializer.Deserialize(fs);
						}
						MessageBox.Show("XML загружен!");
					}
					else if (extension == ".json")
					{
						var json = File.ReadAllText(ofd.FileName);
						data = JsonConvert.DeserializeObject<DataContainer>(json);
						MessageBox.Show("JSON загружен!");
					}
					else
					{
						MessageBox.Show("Ошибка: выберите XML или JSON файл");
						return;
					}

					UpdateTree();
					dataGridView1.DataSource = null;
					dataGridView1.DataSource = data.Children;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Ошибка: " + ex.Message);
				}
			}
		}
	}
}