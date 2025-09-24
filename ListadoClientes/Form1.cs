using Common.Entities;
using Common.Interfaces;

namespace ListadoClientes
{
    public partial class Form1 : Form
    {
        private IUserController controller;
        private List<User> users;
        public Form1(IUserController constroller)
        {
            this.controller = constroller;
            InitializeComponent();
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            users = await this.controller.GetAllUsers();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Id",
                DataPropertyName = "Id"
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre"
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DNI",
                HeaderText = "DNI",
                DataPropertyName = "Dni"
            });

            dataGridView1.DataSource = users;
        }

        private void DataGridViewUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (users == null) return;

            int userId = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
            var user = this.users.FirstOrDefault(u => u.Id == userId);

            if (user == null) return;

            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Columns.Clear();

            dataGridView2.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Número de Cuenta",
                DataPropertyName = "Number"
            });
            dataGridView2.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Balance",
                DataPropertyName = "Balance",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dataGridView2.DataSource = user.Accounts
                                                    .Select(a => new { a.Id, a.Number, a.Balance })
                                                    .ToList();
        }
    }
}
