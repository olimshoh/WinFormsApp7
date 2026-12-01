using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AbiturientApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            DialofForm dialog = new DialogForm();
            dialog.Text = "Добавление города";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                TCity city = new TCity
                {
                    Nazvanie = dialog.Nazvanie_TB.Text.Trim(),
                    Glava    = dialog.Glava_TB.Text.Trim(),
                    Rajony   = Convert.ToInt32(dialog.Rajony_TB.Text.Trim()),
                    Zhiteli  = Convert.ToInt32(dialog.Zhiteli_TB.Text.Trim())
                };
                listBoxAbits.Items.Add(city);
            }
        }

        private void buttonChange_Click(object sender, EventArgs e)
        {
            if (listBoxAbits.Items.Count == 0)
            {
                MessageBox.Show("Нет данных для изменения", "Информация");
                return;
            }
            if (listBoxAbits.SelectedIndex == -1)
            {
                MessageBox.Show("Не выбран элемент в списке", "Информация");
                return;
            }

            TCity city = listBoxAbits.SelectedItem as TCity;
            if (city == null) return;

            DialogForm dialog = new DialogForm();
            dialog.Text = "Изменение данных";
            dialog.Nazvanie_TB.Text = city.Nazvanie;
            dialog.Glava_TB.Text    = city.Glava;
            dialog.Rajony_TB.Text   = city.Rajony.ToString();
            dialog.Zhiteli_TB.Text  = city.Zhiteli.ToString();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                city.Nazvanie = dialog.Nazvanie_TB.Text.Trim();
                city.Glava    = dialog.Glava_TB.Text.Trim();
                city.Rajony   = Convert.ToInt32(dialog.Rajony_TB.Text.Trim());
                city.Zhiteli  = Convert.ToInt32(dialog.Zhiteli_TB.Text.Trim());
                listBoxAbits.Items[listBoxAbits.SelectedIndex] = city;
            }
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (listBoxAbits.SelectedIndex != -1)
                listBoxAbits.Items.RemoveAt(listBoxAbits.SelectedIndex);
            else
                MessageBox.Show("Не выбран элемент в списке", "Информация");
        }

       
        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (listBoxAbits.Items.Count == 0)
            {
                MessageBox.Show("Список городов пуст", "Информация");
                return;
            }

         
            List<TCity> cities = new List<TCity>();
            foreach (var item in listBoxAbits.Items)
            {
                if (item is TCity c) cities.Add(c);
            }

           
            cities.Sort((a, b) => string.Compare(
                a.Nazvanie, b.Nazvanie,
                StringComparison.CurrentCultureIgnoreCase));

           
            List<string> lines = new List<string>();
            foreach (TCity c in cities)
                lines.Add($"{c.Nazvanie} {c.Glava} {c.Rajony} {c.Zhiteli}");

          
            MessageBox.Show(string.Join(Environment.NewLine, lines),
                            "Города по возрастанию наименования");

            
        }
    }
}
