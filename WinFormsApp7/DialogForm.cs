using System;
using System.Windows.Forms;

namespace AbiturientApp
{
    public partial class DialogForm : Form
    {
        public DialogForm()
        {
            InitializeComponent();
        }

        private void DialogForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                try
                {
                    if (Nazvanie_TB.Text.Trim() == "")
                    {
                        Nazvanie_TB.Focus();
                        throw new Exception("Вы не ввели наименование города!");
                    }
                    if (Glava_TB.Text.Trim() == "")
                    {
                        Glava_TB.Focus();
                        throw new Exception("Вы не ввели фамилию главы!");
                    }
                    if (!int.TryParse(Rajony_TB.Text, out int rajony) || rajony < 0)
                    {
                        Rajony_TB.Focus();
                        throw new Exception("Число районов — целое неотрицательное число!");
                    }
                    if (!int.TryParse(Zhiteli_TB.Text, out int zhiteli) || zhiteli < 0)
                    {
                        Zhiteli_TB.Focus();
                        throw new Exception("Число жителей — целое неотрицательное число!");
                    }
                }
                catch (Exception ex)
                {
                    e.Cancel = true;
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
