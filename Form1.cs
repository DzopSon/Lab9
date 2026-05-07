using Lab9;
using System;
using System.Data;
using System.Windows.Forms;

namespace Lab9
{
    public partial class Form1 : Form
    {
        DatabaseManager db = new DatabaseManager();

        public Form1()
        {
            InitializeComponent();

            // Ensure DB table exists
            db.CreateTable();

            // prepare decision combo
            cmbDecyzja.Items.Add("Wyra¿am zgodê");
            cmbDecyzja.Items.Add("Nie wyra¿am zgody");

            // DataGridView setup and initial load
            dgvWnioski.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWnioski.MultiSelect = false;
            dgvWnioski.ReadOnly = true;
            dgvWnioski.AutoGenerateColumns = true;

            RefreshDataGrid();

            dgvWnioski.SelectionChanged += DgvWnioski_SelectionChanged;
        }

        private void btnZapisz_Click(object sender, EventArgs e)
        {
            try
            {
                db.SaveData(

                    txtNumerAlbumu.Text,
                    txtImieNazwisko.Text,
                    txtSemestr.Text,
                    txtKierunek.Text,

                    txtPrzedmiot.Text,
                    txtPunkty.Text,
                    txtProwadzacy.Text,

                    rtbUzasadnienie.Text,

                    dtpStudent.Value.ToString("yyyy-MM-dd"),
                    txtPodpisStudenta.Text,

                    cmbDecyzja.Text,

                    txtKomisja1.Text,
                    txtKomisja2.Text,
                    txtKomisja3.Text,

                    dtpDecyzja.Value.ToString("yyyy-MM-dd"),
                    txtPodpisDecyzji.Text
                );

                MessageBox.Show("Dane zapisane!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh grid so user sees the new record immediately
                RefreshDataGrid();

                // Optionally select last row (recently inserted)
                if (dgvWnioski.Rows.Count > 0)
                {
                    dgvWnioski.ClearSelection();
                    int lastRowIndex = dgvWnioski.Rows.Count - 1;
                    dgvWnioski.Rows[lastRowIndex].Selected = true;
                    dgvWnioski.FirstDisplayedScrollingRowIndex = Math.Max(0, lastRowIndex - 3);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("B³¹d podczas zapisywania danych:\n" + ex.Message, "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnWczytaj_Click(object sender, EventArgs e)
        {
            // If a row is selected, load its values into the form.
            // If no selection, reload the grid from DB.
            try
            {
                if (dgvWnioski.SelectedRows.Count > 0)
                {
                    LoadSelectedRowIntoForm();
                }
                else
                {
                    RefreshDataGrid();
                    MessageBox.Show("Wczytano listê wniosków.", "Wczytywanie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("B³¹d podczas wczytywania:\n" + ex.Message, "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshDataGrid()
        {
            DataTable table = db.ReadData();
            dgvWnioski.DataSource = table;
            // Hide Id column if present (keeps it for internal use)
            if (dgvWnioski.Columns.Contains("Id"))
            {
                dgvWnioski.Columns["Id"].Visible = false;
            }
        }

        private void DgvWnioski_SelectionChanged(object sender, EventArgs e)
        {
            // When the user selects a different row, load its values into the form
            if (dgvWnioski.SelectedRows.Count > 0)
            {
                try
                {
                    LoadSelectedRowIntoForm();
                }
                catch
                {
                    // silently ignore during initial binding
                }
            }
        }

        private void LoadSelectedRowIntoForm()
        {
            if (dgvWnioski.SelectedRows.Count == 0)
                return;

            // The DataBoundItem is a DataRowView when DataTable is used as DataSource
            var drv = dgvWnioski.SelectedRows[0].DataBoundItem as DataRowView;
            if (drv == null)
                return;

            // Safely extract values with checks for DBNull
            string GetString(string columnName)
            {
                if (!drv.Row.Table.Columns.Contains(columnName))
                    return string.Empty;
                var val = drv.Row[columnName];
                return val == DBNull.Value ? string.Empty : val.ToString();
            }

            txtNumerAlbumu.Text = GetString("NumerAlbumu");
            txtImieNazwisko.Text = GetString("ImieNazwisko");
            txtSemestr.Text = GetString("Semestr");
            txtKierunek.Text = GetString("Kierunek");

            txtPrzedmiot.Text = GetString("Przedmiot");
            txtPunkty.Text = GetString("Punkty");
            txtProwadzacy.Text = GetString("Prowadzacy");

            rtbUzasadnienie.Text = GetString("Uzasadnienie");

            // parse dates if possible
            DateTime tmp;
            if (DateTime.TryParse(GetString("DataStudenta"), out tmp))
                dtpStudent.Value = tmp;
            else
                dtpStudent.Value = DateTime.Today;

            txtPodpisStudenta.Text = GetString("PodpisStudenta");

            cmbDecyzja.Text = GetString("Decyzja");

            txtKomisja1.Text = GetString("Komisja1");
            txtKomisja2.Text = GetString("Komisja2");
            txtKomisja3.Text = GetString("Komisja3");

            if (DateTime.TryParse(GetString("DataDecyzji"), out tmp))
                dtpDecyzja.Value = tmp;
            else
                dtpDecyzja.Value = DateTime.Today;

            txtPodpisDecyzji.Text = GetString("PodpisDecyzji");
        }
    }
}
