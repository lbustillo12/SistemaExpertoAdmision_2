using System;
using System.Windows.Forms;

namespace SistemaExpertoAdmision
{
    public partial class Form1 : Form
    {
        // Instancia del Motor de Inferencia
        private MotorInferencia motor = new MotorInferencia();
        private int contadorAspirantes = 0;
        private const int LIMITE = 10;

        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
        }

        private void ConfigurarGrid()
        {
            dgvresultado.Columns.Clear();
            dgvresultado.Columns.Add("Nombre", "Nombre del Aspirante");
            dgvresultado.Columns.Add("Mat", "Nota Matemáticas");
            dgvresultado.Columns.Add("Psi", "Nota Psicología");
            dgvresultado.Columns.Add("Promedio", "Promedio");
            dgvresultado.Columns.Add("Resultado", "Acción (Inferencia)");
            dgvresultado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblConta.Text = $"Aspirantes: {contadorAspirantes} / {LIMITE}";
        }

        private void Btnregistro_Click_1(object sender, EventArgs e)
        {
            if (contadorAspirantes >= LIMITE)
            {
                MessageBox.Show("Ya se han procesado los 10 aspirantes.", "Límite Alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre) ||
                !double.TryParse(txtMatematicas.Text, out double mat) ||
                !double.TryParse(txtPsicologia.Text, out double psi))
            {
                MessageBox.Show("Por favor, llene todos los campos con datos válidos.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (mat < 0 || mat > 100 || psi < 0 || psi > 100)
            {
                MessageBox.Show("Las notas deben estar entre 0 y 100.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            HechoAspirante hechosActuales = new HechoAspirante
            {
                NotaMatematica = mat,
                NotaPsicologica = psi
            };

            string resultadoInferencia = motor.Evaluar(hechosActuales);

            double promedio = (mat + psi) / 2;

            dgvresultado.Rows.Add(nombre, mat, psi, promedio, resultadoInferencia);

            contadorAspirantes++;
            lblConta.Text = $"Aspirantes: {contadorAspirantes} / {LIMITE}";

            LimpiarCampos();

            if (contadorAspirantes == LIMITE)
            {
                BloquearControles();
                MessageBox.Show("¡Muestra de 10 aspirantes completada a través del Motor de Inferencia!", "Proceso Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.BtnCalculo.Visible = true;
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtMatematicas.Clear();
            txtPsicologia.Clear();
            txtNombre.Focus();
        }

        private void BloquearControles()
        {
            txtNombre.Enabled = false;
            txtMatematicas.Enabled = false;
            txtPsicologia.Enabled = false;
            Btnregistro.Enabled = false;
        }

        private void dgvresultado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnCalculo_Click(object sender, EventArgs e)
        {
            obtenerDosMejoresCalificaciones(dgvresultado);
        }

        private void obtenerDosMejoresCalificaciones(DataGridView data)
        {
            string persona1 = "";
            string persona2 = "";
            double promedio1 = -1;
            double promedio2 = -1;

            foreach (DataGridViewRow fila in data.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }

                if (fila.Cells[0].Value == null ||
                    fila.Cells[1].Value == null ||
                    fila.Cells[2].Value == null)
                {
                    continue;
                }

                string nombre = fila.Cells[0].Value.ToString();

                double notaMat = Convert.ToDouble(fila.Cells[1].Value);
                double notaPsi = Convert.ToDouble(fila.Cells[2].Value);

                double promedioActual = (notaMat + notaPsi) / 2;

                if (promedioActual > promedio1)
                {
                    promedio2 = promedio1;
                    persona2 = persona1;

                    promedio1 = promedioActual;
                    persona1 = nombre;
                }
                else if (promedioActual > promedio2)
                {
                    promedio2 = promedioActual;
                    persona2 = nombre;
                }
            }

            MessageBox.Show("La beca completa es para " + persona1 + " con un promedio de " + promedio1);
            MessageBox.Show("La media beca es para " + persona2 + " con un promedio de " + promedio2);
        }
    }
}
