namespace calculadora
{
    public partial class Form1 : Form
    {
        public bool iniciarNuevaEntrada = true;
        private string? operacionpendiente;
        private decimal acumulador;
        public Form1()
        {
            InitializeComponent();
        }
        public void BotonDigito_Click(Object sender, EventArgs args)
        {
            if (sender is not Button boton)
            {
                return;
            }
            AgregarAPantalla(boton.Text);
        }
        private void AgregarAPantalla(string valor)
        {
            if (iniciarNuevaEntrada)
            {
                txtPantalla.Text = valor == "." ? "0." : valor;
                iniciarNuevaEntrada = false;
                return;
            }
            if (valor == "." && txtPantalla.Text.Contains(".", StringComparison.Ordinal))
            {
                return;
            }
            if ((txtPantalla.Text == "0" || txtPantalla.Text == "-0") && valor != ".")
            {
                txtPantalla.Text = txtPantalla.Text.StartsWith("-", StringComparison.Ordinal) ? $"-{valor}" : valor;
                return;
            }
            txtPantalla.Text += valor;
        }
        private void BotonOperador(Object sender, EventArgs args)
        {
            if (sender is not Button boton || boton.Tag is not string operadorSeleccionado)
            {
                return;
            }
            if (!ObtenerValorPantalla(out var valoractual))
            {
                return;
            }
            if (operacionpendiente is not null && !iniciarNuevaEntrada)
            {
                if (!AplicarOperacionPendiente(valoractual, out var resultadoIntermedio))
                {
                    return;
                }
                acumulador = resultadoIntermedio;
                txtPantalla.Text = acumulador.ToString("0.############");
            }
            else
            {
                acumulador = valoractual;
            }
            operacionpendiente = operadorSeleccionado;
            iniciarNuevaEntrada = true;
            lblOperacion.Text = $"{acumulador.ToString("0.############")} {operadorSeleccionado}";
        }

        private bool AplicarOperacionPendiente(decimal valoractual, out decimal resultadoIntermedio)
        {
            resultadoIntermedio = acumulador;
            switch (operacionpendiente)
            {
                case "+":
                    resultadoIntermedio = acumulador + valoractual;
                    return true;
                case "-":
                    resultadoIntermedio = acumulador + valoractual;
                    return true;
                case "*":
                    resultadoIntermedio = acumulador + valoractual;
                    return true;
                case "/":
                    if (valoractual == 0)
                    {
                        MessageBox.Show("No se puede dividir por cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //TODO: lImpiar panatalla
                        return false;
                    }
                    resultadoIntermedio = acumulador / valoractual;
                    return true;
                default:
                    return false;

            }
        }

        private bool ObtenerValorPantalla(out decimal valor)
        {
            return decimal.TryParse(txtPantalla.Text, out valor);
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (operacionpendiente is null || !ObtenerValorPantalla(out var valoractual))
            {
                return;
            }
            if (iniciarNuevaEntrada)
            {
                valoractual = acumulador;
            }
            var valorAnterior = acumulador;
            if (!AplicarOperacionPendiente(valoractual, out var resultado))
            {
                return;
            }
            txtPantalla.Text = FormatearValor(resultado);
            lblOperacion.Text = $"{FormatearValor(valorAnterior)} {operacionpendiente} {FormatearValor(valoractual)} =";
            acumulador = resultado;
            operacionpendiente = null;
            iniciarNuevaEntrada = true;
        }
        private static string FormatearValor(decimal valor)
        {
            return valor.ToString("0.############");
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (iniciarNuevaEntrada)
            {
                return;
            }
            if (txtPantalla.Text.Length == 1 || (txtPantalla.Text.Length == 2 && txtPantalla.Text.StartsWith("-")))
            {
                txtPantalla.Text = "0";
                iniciarNuevaEntrada = true;
                return;
            }
            txtPantalla.Text = txtPantalla.Text[..^1];
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            acumulador = 0;
            operacionpendiente = null;
            txtPantalla.Text = "0"; 
            lblOperacion.Text = "Lista para calcular";
        }
    }
}
