namespace Ejercicio3_IC_6932084
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
           
        }

        //se ejecuta cuando presionamos el boton
        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                //convierte el texto en double
                double c1 = double.Parse(calificacion1.Text);
                double c2 = double.Parse(calificacion2.Text);
                double c3 = double.Parse(calificacion3.Text);
                double c4 = double.Parse(calificacion4.Text);
                double c5 = double.Parse(calificacion5.Text);

                //calcula el promedio
                double promedio = (c1 + c2 + c3 + c4 + c5) / 5;

                resultadoLabel.Text = $"El promedio es: {promedio:F2}";
            }
            catch
            {
                resultadoLabel.Text = "Por favor ingrese solo números válidos.";
            }
        }
    }
}
