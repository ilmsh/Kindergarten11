using System;
using System.Windows.Forms;
using Kindergarten11.Models;

namespace Kindergarten11.Forms
{
	public partial class DetailForm : Form
	{
		public DetailForm(object item)
		{
			InitializeComponent();

			this.Text = "Подробная информация";
			this.Size = new System.Drawing.Size(450, 450);
			this.StartPosition = FormStartPosition.CenterParent;

			this.Controls.Clear();

			var txtInfo = new TextBox();
			txtInfo.Multiline = true;
			txtInfo.Dock = DockStyle.Fill;
			txtInfo.ScrollBars = ScrollBars.Vertical;
			txtInfo.ReadOnly = true;

			var btnClose = new Button();
			btnClose.Text = "Закрыть";
			btnClose.Dock = DockStyle.Bottom;
			btnClose.Height = 35;
			btnClose.Click += btnClose_Click;

			this.Controls.Add(txtInfo);
			this.Controls.Add(btnClose);

			var text = "";

			if (item is Child child)
			{
				text = "=== РЕБЕНОК ===\r\n" +
						"Id: " + child.Id + "\r\n" +
						"Имя: " + child.Name + "\r\n" +
						"Возраст: " + child.Age + "\r\n\r\n" +
						"=== РОДИТЕЛИ ===\r\n" +
						"Мама: " + child.Parents.MotherName + "\r\n" +
						"Папа: " + child.Parents.FatherName + "\r\n\r\n" +
						"=== АДРЕС ===\r\n" +
						"Город: " + child.Address.City + "\r\n" +
						"Улица: " + child.Address.Street + "\r\n" +
						"Дом: " + child.Address.HouseNumber;
			}
			else if (item is Group group)
			{
				text = "=== ГРУППА ===\r\n" +
						"Id: " + group.Id + "\r\n" +
						"Название: " + group.Name + "\r\n" +
						"Количество детей: " + group.ChildCount + "\r\n\r\n" +
						"=== РАСПИСАНИЕ ===\r\n" +
						"Воспитатель: " + group.ScheduleInfo.TeacherName + "\r\n" +
						"Комната: " + group.ScheduleInfo.RoomNumber + "\r\n\r\n" +
						"=== РАСПОЛОЖЕНИЕ ===\r\n" +
						"Корпус: " + group.Location.Building + "\r\n" +
						"Этаж: " + group.Location.Floor + "\r\n" +
						"Крыло: " + group.Location.Wing;
			}
			else if (item is Teacher teacher)
			{
				text = "=== ВОСПИТАТЕЛЬ ===\r\n" +
						"Id: " + teacher.Id + "\r\n" +
						"Имя: " + teacher.Name + "\r\n" +
						"Возраст: " + teacher.Age + "\r\n\r\n" +
						"=== КОНТАКТЫ ===\r\n" +
						"Телефон: " + teacher.Contact.Phone + "\r\n" +
						"Email: " + teacher.Contact.Email + "\r\n\r\n" +
						"=== РАБОТА ===\r\n" +
						"Опыт: " + teacher.Work.Experience + "\r\n" +
						"Образование: " + teacher.Work.Education + "\r\n" +
						"Категория: " + teacher.Work.Category;
			}

			txtInfo.Text = text;

			if (text == "")
			{
				txtInfo.Text = "Нет данных для отображения.\n\nТип объекта: " + item.GetType().Name;
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}