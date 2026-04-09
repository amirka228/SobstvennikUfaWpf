using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace SobstvennikUfaWpf
{
    public partial class CasesPage : Page
    {
        public CasesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();

                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Дела", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                DGridCases.ItemsSource = dt.DefaultView;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = DGridCases.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования");
                return;
            }

            Manager.MainFrame.Navigate(new AddEditPage(selectedRow));
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = DGridCases.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите запись для удаления");
                return;
            }

            int caseId = (int)selectedRow["ДелоID"];

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Дела WHERE ДелоID = @id", conn);
                cmd.Parameters.AddWithValue("@id", caseId);
                cmd.ExecuteNonQuery();
            }

            LoadData();
        }
    }
}