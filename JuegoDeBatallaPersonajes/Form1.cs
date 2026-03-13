using System.Runtime.InteropServices;

namespace JuegoDeBatallaPersonajes
{
    public partial class Form1 : Form
    {
        Personaje jugador;
        Personaje enemigo;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            switch (cmbPersonaje.Text)
            {
                case "Guerrero":
                    jugador = new Guerrero();
                    break;
                case "Mago":
                    jugador = new Mago();
                    break;
                case "Arquero":
                    jugador = new Arquero();
                    break;
            }

            enemigo = new Personaje("Enemigo", 100, 12);
            pbVidaJugador.Maximum = jugador.Vida;
            pbVidaJugador.Value = jugador.Vida;

            pbVidaEnemigo.Maximum = enemigo.Vida;
            pbVidaEnemigo.Value = enemigo.Vida;

            txtLog.Clear();
            txtLog.AppendText($"❥ {jugador.Nombre} listo para combatir!\n");
            txtLog.AppendText($"❥ Enemigo aparece con {enemigo.Vida} de vida!\n");

            switch (cmbPersonaje.Text)
            {
                case "Guerrero":
                    jugador = new Guerrero();
                    picPersonaje.Image = Image.FromFile(
                        Path.Combine(Application.StartupPath, "Imágenes", "guerrero.png"));
                    break;

                case "Mago":
                    jugador = new Mago();
                    picPersonaje.Image = Image.FromFile(
                        Path.Combine(Application.StartupPath, "Imágenes", "mago.png"));
                    break;

                case "Arquero":
                    jugador = new Arquero();
                    picPersonaje.Image = Image.FromFile(
                        Path.Combine(Application.StartupPath, "Imágenes", "arquero.png"));

                    break;

                    enemigo = new Personaje("Enemigo", 100, 12);

                    pbVidaJugador.Minimum = jugador.Vida;
                    pbVidaJugador.Value = jugador.Vida;

                    pbVidaEnemigo.Maximum = enemigo.Vida;
                    pbVidaEnemigo.Value = enemigo.Vida;

                    txtLog.Clear();
                    txtLog.AppendText($" {jugador.Nombre} listo para combatir!\n");
                    txtLog.AppendText($" Enemigo aparece con {enemigo.Vida} de vida!\n");
            }
        }
        private void btnAtacar_Click(object sender, EventArgs e)
        {
            if (jugador == null || enemigo == null)
            {
                MessageBox.Show("Primero crea tu personaje!");
                return;
            }

            // Jugador ataca
            int daño = jugador.Atacar();
            enemigo.Vida -= daño;
            txtLog.AppendText($"⚔️ {jugador.Nombre} hizo {daño} de daño\n");

            // Verificar si el enemigo murió
            if (enemigo.Vida <= 0)
            {
                enemigo.Vida = 0;
                pbVidaEnemigo.Value = 0;
                txtLog.AppendText("🏆 ¡Ganaste!\n");
                MessageBox.Show("¡Ganaste!");
                return;
            }

            // Enemigo contraataca
            int contra = rnd.Next(5, 15);
            jugador.Vida -= contra;
            txtLog.AppendText($"Enemigo hizo {contra} de daño\n");

            // Verificar si el jugador murió
            if (jugador.Vida <= 0)
            {
                jugador.Vida = 0;
                pbVidaJugador.Value = 0;
                txtLog.AppendText("💀 ¡Perdiste!\n");
                MessageBox.Show("¡Perdiste!");
                return;
            }

            // Actualizar barras de vida
            pbVidaJugador.Value = jugador.Vida;
            pbVidaEnemigo.Value = enemigo.Vida;

            txtLog.AppendText($"❤️ Tu vida: {jugador.Vida} |  Enemigo: {enemigo.Vida}\n");
            txtLog.AppendText("─────────────────\n");
        }

        private void btEspecial_Click(object sender, EventArgs e)
        {
            if (jugador == null || enemigo == null)
            {
                MessageBox.Show("== Primero crea tu personaje ==");
                return;
            }

            //Daño especial = ataque * 2
            int daño = jugador.Ataque * 2;
            enemigo.Vida -= daño;
            txtLog.AppendText($"🔥 {jugador.Nombre} usó ataque especial e hizo {daño} de daño\n");

            // Verificar si el enemigo murió
            if (enemigo.Vida <= 0)
            {
                enemigo.Vida = 0;
                pbVidaEnemigo.Value = 0;
                txtLog.AppendText("🏆 ¡Ganaste!\n");
                MessageBox.Show("¡Ganaste!");
                return;
            }

            // Enemigo contraataca 
            int contra = rnd.Next(10, 20);
            jugador.Vida -= contra;
            txtLog.AppendText($"Enemigo hizo contraataque con {contra} de daño\n");

            //Verificar si el jugador murió
            if (jugador.Vida <= 0)
            {
                jugador.Vida = 0;
                pbVidaJugador.Value = 0;
                txtLog.AppendText("💀 ¡Perdiste!\n");
                MessageBox.Show("¡Perdiste!");
                return;
            }

            //actualizar barras de vida
            pbVidaJugador.Value = jugador.Vida;
            pbVidaEnemigo.Value = enemigo.Vida;

            txtLog.AppendText($" Tu vida: {jugador.Vida} | Enemigo: {enemigo.Vida}\n");
            txtLog.AppendText("─────────────────\n");
        }

        private void pbVidaJugador_Click(object sender, EventArgs e)
        {

        }

        private void lblVidEnemigo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            //añadir la imagen del enemigo
            picEnemigo.Image = Image.FromFile(
                Path.Combine(Application.StartupPath, "Imágenes", "enemigo.png"));
        }

        private void cmbPersonaje_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
