using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace SobstvennikUfaWpf
{
    public partial class AddEditPage : Page
    {
        private int _caseId = 0;

        public AddEditPage()
        {
            InitializeComponent();
        }

        public AddEditPage(DataRowView selectedRow)
        {
            InitializeComponent();

            _caseId = Convert.ToInt32(selectedRow["ДелоID"]);

            TbClientID.Text = selectedRow["КлиентID"].ToString();
            TbLawyerID.Text = selectedRow["ЮристID"].ToString();
            TbServiceID.Text = selectedRow["УслугаID"].ToString();
            TbStatusID.Text = selectedRow["СтатусID"].ToString();

            if (selectedRow["ДатаНачала"] != DBNull.Value)
                DpStart.SelectedDate = Convert.ToDateTime(selectedRow["ДатаНачала"]);

            if (selectedRow["ДатаОкончания"] != DBNull.Value)
                DpEnd.SelectedDate = Convert.ToDateTime(selectedRow["ДатаОкончания"]);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();

                SqlCommand cmd;

                if (_caseId == 0)
                {
                    cmd = new SqlCommand(@"
INSERT INTO Дела (КлиентID, ЮристID, УслугаID, СтатусID, ДатаНачала, ДатаОкончания)
VALUES (@client, @lawyer, @service, @status, @start, @end)", conn);
                }
                else
                {
                    cmd = new SqlCommand(@"
UPDATE Дела
SET КлиентID = @client,
    ЮристID = @lawyer,
    УслугаID = @service,
    СтатусID = @status,
    ДатаНачала = @start,
    ДатаОкончания = @end
WHERE ДелоID = @id", conn);

                    cmd.Parameters.AddWithValue("@id", _caseId);
                }

                cmd.Parameters.AddWithValue("@client", int.Parse(TbClientID.Text));
                cmd.Parameters.AddWithValue("@lawyer", int.Parse(TbLawyerID.Text));
                cmd.Parameters.AddWithValue("@service", int.Parse(TbServiceID.Text));
                cmd.Parameters.AddWithValue("@status", int.Parse(TbStatusID.Text));
                cmd.Parameters.AddWithValue("@start", (object)DpStart.SelectedDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@end", (object)DpEnd.SelectedDate ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Данные сохранены");
            Manager.MainFrame.GoBack();
        }
    }
}