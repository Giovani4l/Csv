using System.Data;
using System.Text;

namespace Csv
{
    public partial class Form1 : Form
    {
        private DataTable csvDataTable;

        public Form1()
        {
            InitializeComponent();
            csvDataTable = new DataTable();
        }

        private void btnOpenCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
                openFileDialog.Title = "Seleccionar archivo CSV";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadCsvFile(openFileDialog.FileName);
                        toolStripStatusLabel1.Text = $"Archivo cargado: {Path.GetFileName(openFileDialog.FileName)} - {csvDataTable.Rows.Count} registros";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        toolStripStatusLabel1.Text = "Error al cargar archivo";
                    }
                }
            }
        }

        private void btnSaveCsv_Click(object sender, EventArgs e)
        {
            if (csvDataTable == null || csvDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
                saveFileDialog.Title = "Guardar archivo CSV";
                saveFileDialog.DefaultExt = "csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        SaveCsvFile(saveFileDialog.FileName);
                        toolStripStatusLabel1.Text = $"Archivo guardado: {Path.GetFileName(saveFileDialog.FileName)}";
                        MessageBox.Show("Archivo guardado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        toolStripStatusLabel1.Text = "Error al guardar archivo";
                    }
                }
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (csvDataTable == null || csvDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para eliminar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una o más filas para eliminar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"¿Está seguro de eliminar {dataGridView1.SelectedRows.Count} fila(s)?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            dataGridView1.Rows.Remove(row);
                        }
                    }

                    toolStripStatusLabel1.Text = $"Filas eliminadas - {csvDataTable.Rows.Count} registros restantes";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar filas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            csvDataTable = new DataTable();
            // Agregamos columnas por defecto para que el usuario pueda empezar a escribir
            csvDataTable.Columns.Add("Columna1");
            csvDataTable.Columns.Add("Columna2");
            csvDataTable.Columns.Add("Columna3");

            dataGridView1.DataSource = csvDataTable;
            toolStripStatusLabel1.Text = "Nuevo archivo creado";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Por favor, ingrese un texto para buscar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool found = false;
            dataGridView1.ClearSelection();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchText))
                    {
                        row.Selected = true;
                        if (!found)
                        {
                            dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        }
                        found = true;
                        break; // Selecciona la fila y pasa a la siguiente
                    }
                }
            }

            if (found)
            {
                toolStripStatusLabel1.Text = $"Búsqueda completada: '{txtSearch.Text}'";
            }
            else
            {
                MessageBox.Show("No se encontraron coincidencias.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                toolStripStatusLabel1.Text = "Búsqueda sin resultados";
            }
        }

        private void btnAddColumn_Click(object sender, EventArgs e)
        {
            if (csvDataTable == null)
            {
                csvDataTable = new DataTable();
                dataGridView1.DataSource = csvDataTable;
            }

            string columnName = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el nombre de la nueva columna:", "Agregar Columna", $"Columna{csvDataTable.Columns.Count + 1}");

            if (!string.IsNullOrWhiteSpace(columnName))
            {
                if (csvDataTable.Columns.Contains(columnName))
                {
                    MessageBox.Show("Ya existe una columna con ese nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                csvDataTable.Columns.Add(columnName);
                toolStripStatusLabel1.Text = $"Columna '{columnName}' agregada";
            }
        }

        private void btnRenameColumn_Click(object sender, EventArgs e)
        {
            if (csvDataTable == null || csvDataTable.Columns.Count == 0)
            {
                MessageBox.Show("No hay columnas para renombrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView1.CurrentCell == null)
            {
                MessageBox.Show("Por favor, seleccione una celda en la columna que desea renombrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int columnIndex = dataGridView1.CurrentCell.ColumnIndex;
            string oldName = csvDataTable.Columns[columnIndex].ColumnName;

            string newName = Microsoft.VisualBasic.Interaction.InputBox($"Ingrese el nuevo nombre para la columna '{oldName}':", "Renombrar Columna", oldName);

            if (!string.IsNullOrWhiteSpace(newName) && newName != oldName)
            {
                if (csvDataTable.Columns.Contains(newName))
                {
                    MessageBox.Show("Ya existe una columna con ese nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                csvDataTable.Columns[columnIndex].ColumnName = newName;
                toolStripStatusLabel1.Text = $"Columna '{oldName}' renombrada a '{newName}'";
            }
        }

        private void LoadCsvFile(string filePath)
        {
            csvDataTable = new DataTable();

            using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
            {
                string? headerLine = reader.ReadLine();
                if (headerLine == null)
                {
                    throw new Exception("El archivo CSV está vacío");
                }

                string[] headers = ParseCsvLine(headerLine);
                foreach (string header in headers)
                {
                    csvDataTable.Columns.Add(header.Trim());
                }

                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string[] values = ParseCsvLine(line);

                        if (values.Length == headers.Length)
                        {
                            csvDataTable.Rows.Add(values);
                        }
                        else
                        {
                            DataRow row = csvDataTable.NewRow();
                            for (int i = 0; i < Math.Min(values.Length, headers.Length); i++)
                            {
                                row[i] = values[i];
                            }
                            csvDataTable.Rows.Add(row);
                        }
                    }
                }
            }

            dataGridView1.DataSource = csvDataTable;
        }

        private void SaveCsvFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                StringBuilder headerLine = new StringBuilder();
                for (int i = 0; i < csvDataTable.Columns.Count; i++)
                {
                    headerLine.Append(EscapeCsvField(csvDataTable.Columns[i].ColumnName));
                    if (i < csvDataTable.Columns.Count - 1)
                    {
                        headerLine.Append(',');
                    }
                }
                writer.WriteLine(headerLine.ToString());

                foreach (DataRow row in csvDataTable.Rows)
                {
                    StringBuilder line = new StringBuilder();
                    for (int i = 0; i < csvDataTable.Columns.Count; i++)
                    {
                        line.Append(EscapeCsvField(row[i]?.ToString() ?? string.Empty));
                        if (i < csvDataTable.Columns.Count - 1)
                        {
                            line.Append(',');
                        }
                    }
                    writer.WriteLine(line.ToString());
                }
            }
        }

        private string[] ParseCsvLine(string line)
        {
            List<string> values = new List<string>();
            bool inQuotes = false;
            StringBuilder currentValue = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentValue.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(currentValue.ToString());
                    currentValue.Clear();
                }
                else
                {
                    currentValue.Append(c);
                }
            }

            values.Add(currentValue.ToString());
            return values.ToArray();
        }

        private string EscapeCsvField(string field)
        {
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
    }
}
