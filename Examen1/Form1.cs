namespace Examen1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculo_Click(object sender, EventArgs e)
        {
            //variables para hacer calculos
            double Sueldo = 0;
            double ISR = 0;
            double excedente = 0;
            double sueldoneto = 0;
            //obtener el sueldo de el campo de texto
            Sueldo = Convert.ToDouble(tbSueldo.Text);

            //verificar que sea un valor valido
            if (Sueldo <= 0)
            {
                MessageBox.Show("Inserte un sueldo Valido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //guardo la tabla arreglos
            double[] limiteInferio = { 0.01, 746.05, 6332.06, 11128.02, 12935.83, 15487.72, 31236.50, 49233.01, 93993.91, 125325.21, 375975.62 };
            double[] limiteSuperior = { 746.04, 6332.05, 11128.01, 12935.82, 12935.82, 15487.71, 31236.49, 49233, 93993.90, 125325.20, 375975.61 };
            double[] cuotafija = { 0.00, 14.32, 371.83, 893.63, 1318.26, 1972.12, 5850.76, 10837.02, 26177.04, 38243.68, 142119.38 };

            //ISR = Cuota fija + (Sueldo − Límite inferior) × Porcentaje
            //calculo el ISR segun el limite inferior y superior
            if (Sueldo >= limiteInferio[0] && Sueldo <= limiteSuperior[0])
            {
                excedente = Sueldo - limiteInferio[0];
                ISR = cuotafija[0] + (excedente) * (1.92 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[1] && Sueldo <= limiteSuperior[1])
            {
                excedente = Sueldo - limiteInferio[1];
                ISR = cuotafija[1] + (excedente) * (6.40 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[2] && Sueldo <= limiteSuperior[2])
            {
                excedente = Sueldo - limiteInferio[2];
                ISR = cuotafija[2] + (excedente) * (10.88 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[3] && Sueldo <= limiteSuperior[3])
            {
                excedente = Sueldo - limiteInferio[3];
                ISR = cuotafija[3] + (excedente) * (16 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[4] && Sueldo <= limiteSuperior[4])
            {
                excedente = Sueldo - limiteInferio[4];
                ISR = cuotafija[4] + (excedente) * (17.92 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[5] && Sueldo <= limiteSuperior[5])
            {
                excedente = Sueldo - limiteInferio[5];
                ISR = cuotafija[5] + (excedente) * (21.36 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[6] && Sueldo <= limiteSuperior[6])
            {
                excedente = Sueldo - limiteInferio[6];
                ISR = cuotafija[6] + (excedente) * (23.52 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[7] && Sueldo <= limiteSuperior[7])
            {
                excedente = Sueldo - limiteInferio[7];
                ISR = cuotafija[7] + (excedente) * (30 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[8] && Sueldo <= limiteSuperior[8])
            {
                excedente = Sueldo - limiteInferio[8];
                ISR = cuotafija[8] + (excedente) * (32 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[9] && Sueldo <= limiteSuperior[9])
            {
                excedente = Sueldo - limiteInferio[9];
                ISR = cuotafija[9] + (excedente) * (34 / 100);
                sueldoneto = Sueldo - ISR;
            }

            if (Sueldo >= limiteInferio[10])
            {
                excedente = Sueldo - limiteInferio[10];
                ISR = cuotafija[10] + (excedente) * (35 / 100);
                sueldoneto = Sueldo - ISR;
            }

            sueldoneto = Double.Round(sueldoneto, 2);
            excedente = Double.Round(excedente,2);
            ISR = Double.Round(ISR,2);


            lblSueldo.Text = sueldoneto.ToString();
            lblExcedente.Text = excedente.ToString();
            lblISR.Text = ISR.ToString();



        }

       
    }
}
