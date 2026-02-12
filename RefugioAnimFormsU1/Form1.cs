namespace RefugioAnimFormsU1
{
    public partial class Form1 : Form
    {

        List<Animal> misAnimales = new List<Animal>();
        public Form1()
        {
            InitializeComponent();
            ComboEspecie.Items.Add("Perro");
            ComboEspecie.Items.Add("Gato");
            ComboEspecie.Items.Add("Tortuga");
            ComboEspecie.Items.Add("Conejo");
            ComboEspecie.Items.Add("Loro");
            ComboEspecie.Items.Add("Hamster");
            ComboEspecie.Items.Add("Otro");
            ComboEspecie.SelectedIndex = 0;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = textNombre.Text;
            int edad = (int)numEdad.Value;
            string especie = ComboEspecie.SelectedItem.ToString();


            Animal nuevoAnimal;

            switch (especie)
            {
                case "Perro":
                    nuevoAnimal = new Perro(nombre, edad);
                    break;
                case "Gato":
                    nuevoAnimal = new Gato(nombre, edad);
                    break;
                case "Tortuga":
                    nuevoAnimal = new Tortuga(nombre, edad);
                    break;
                case "Conejo":
                    nuevoAnimal = new Conejo(nombre, edad);
                    break;
                case "Loro":
                    nuevoAnimal = new Animal { Nombre = nombre, Edad = edad, Especie = "Loro" };
                    break;
                case "Hamster":
                    nuevoAnimal = new Animal { Nombre = nombre, Edad = edad, Especie = "Hamster" };
                    break;
                case "Otro":
                    string cualEspecie = txtCualEspecie.Text;
                    if (string.IsNullOrWhiteSpace(cualEspecie))
                    {
                        MessageBox.Show("Por favor, ingrese la especie.");
                        return;
                    }
                    nuevoAnimal = new Animal { Nombre = nombre, Edad = edad, Especie = cualEspecie };
                    break;
                default:
                    MessageBox.Show("Especie no reconocida.");
                    return;
            }

            misAnimales.Add(nuevoAnimal);
            ActualizarListaVisual();
            textNombre.Clear();
            numEdad.Value = 0;
        }

        private void ActualizarListaVisual()
        {
            listAnimales.Items.Clear();
            foreach (var animal in misAnimales)
            {
                listAnimales.Items.Add(animal.ToString());
            }
        }

        private void ComboEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {
            string especieSeleccionada = ComboEspecie.SelectedItem.ToString();
            if (especieSeleccionada == "Otro")
            {
                txtCualEspecie.Enabled = true;
            }
            else
            {
                txtCualEspecie.Enabled = false;
            }

        }

        private void listAnimales_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
