using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace proyecto16
{
    public partial class Form1 : Form
    {
        private Button btnCargarImagen;
        private Button btnGuardarImagen;
        private Button btnEliminarImagen;
        private Button btnFiltroBN;
        private Button btnFiltroSepia;
        private Button btnRotarDerecha;
        private Button btnRotarIzquierda;
        private PictureBox pictureBoxImagen;
        private ListBox listBoxImagenes;
        private Label lblTitulo;
        private Label lblEstadisticas;
        private Panel panelControles;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private FolderBrowserDialog folderBrowserDialog;

        private List<string> imagenesCargadas = new List<string>();
        private Image imagenActual;
        private string carpetaImagenes = "ImagenesApp";

        public Form1()
        {
            InitializeCustomComponents();
            CrearCarpetaImagenes();
        }

        private void InitializeCustomComponents()
        {
            // Configurar el formulario
            this.Text = "Image Upload App - Subida de Imágenes";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Crear carpeta para imágenes
            if (!Directory.Exists(carpetaImagenes))
                Directory.CreateDirectory(carpetaImagenes);

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "📷 IMAGE UPLOAD APP";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkBlue;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(350, 15);
            this.Controls.Add(lblTitulo);

            // PictureBox para mostrar imagen
            pictureBoxImagen = new PictureBox();
            pictureBoxImagen.Location = new Point(300, 60);
            pictureBoxImagen.Size = new Size(450, 350);
            pictureBoxImagen.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxImagen.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxImagen.BackColor = Color.LightGray;
            pictureBoxImagen.Paint += (s, e) =>
            {
                if (pictureBoxImagen.Image == null)
                {
                    e.Graphics.DrawString("Imagen no seleccionada\nHaz clic en 'Cargar Imagen'",
                        new Font("Arial", 12), Brushes.Gray, 150, 150);
                }
            };
            this.Controls.Add(pictureBoxImagen);

            // ListBox para lista de imágenes
            listBoxImagenes = new ListBox();
            listBoxImagenes.Location = new Point(30, 60);
            listBoxImagenes.Size = new Size(250, 350);
            listBoxImagenes.SelectionMode = SelectionMode.MultiExtended;
            listBoxImagenes.SelectedIndexChanged += ListBoxImagenes_SelectedIndexChanged;
            this.Controls.Add(listBoxImagenes);

            // Panel de controles
            panelControles = new Panel();
            panelControles.Location = new Point(300, 420);
            panelControles.Size = new Size(450, 150);
            panelControles.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelControles);

            // Botón Cargar Imagen
            btnCargarImagen = new Button();
            btnCargarImagen.Text = "📂 Cargar Imagen";
            btnCargarImagen.Size = new Size(120, 35);
            btnCargarImagen.Location = new Point(20, 20);
            btnCargarImagen.BackColor = Color.LightBlue;
            btnCargarImagen.Click += BtnCargarImagen_Click;
            panelControles.Controls.Add(btnCargarImagen);

            // Botón Guardar Imagen
            btnGuardarImagen = new Button();
            btnGuardarImagen.Text = "💾 Guardar";
            btnGuardarImagen.Size = new Size(100, 35);
            btnGuardarImagen.Location = new Point(150, 20);
            btnGuardarImagen.BackColor = Color.LightGreen;
            btnGuardarImagen.Click += BtnGuardarImagen_Click;
            panelControles.Controls.Add(btnGuardarImagen);

            // Botón Eliminar Imagen
            btnEliminarImagen = new Button();
            btnEliminarImagen.Text = "🗑️ Eliminar";
            btnEliminarImagen.Size = new Size(100, 35);
            btnEliminarImagen.Location = new Point(260, 20);
            btnEliminarImagen.BackColor = Color.LightCoral;
            btnEliminarImagen.Click += BtnEliminarImagen_Click;
            panelControles.Controls.Add(btnEliminarImagen);

            // Botón Filtro Blanco y Negro
            btnFiltroBN = new Button();
            btnFiltroBN.Text = "⚫ Blanco/Negro";
            btnFiltroBN.Size = new Size(120, 35);
            btnFiltroBN.Location = new Point(20, 70);
            btnFiltroBN.BackColor = Color.LightGray;
            btnFiltroBN.Click += BtnFiltroBN_Click;
            panelControles.Controls.Add(btnFiltroBN);

            // Botón Filtro Sepia
            btnFiltroSepia = new Button();
            btnFiltroSepia.Text = "🟤 Sepia";
            btnFiltroSepia.Size = new Size(100, 35);
            btnFiltroSepia.Location = new Point(150, 70);
            btnFiltroSepia.BackColor = Color.LightGoldenrodYellow;
            btnFiltroSepia.Click += BtnFiltroSepia_Click;
            panelControles.Controls.Add(btnFiltroSepia);

            // Botón Rotar Derecha
            btnRotarDerecha = new Button();
            btnRotarDerecha.Text = "↷ Rotar Der";
            btnRotarDerecha.Size = new Size(100, 35);
            btnRotarDerecha.Location = new Point(260, 70);
            btnRotarDerecha.BackColor = Color.LightYellow;
            btnRotarDerecha.Click += BtnRotarDerecha_Click;
            panelControles.Controls.Add(btnRotarDerecha);

            // Botón Rotar Izquierda
            btnRotarIzquierda = new Button();
            btnRotarIzquierda.Text = "↶ Rotar Izq";
            btnRotarIzquierda.Size = new Size(100, 35);
            btnRotarIzquierda.Location = new Point(370, 70);
            btnRotarIzquierda.BackColor = Color.LightYellow;
            btnRotarIzquierda.Click += BtnRotarIzquierda_Click;
            panelControles.Controls.Add(btnRotarIzquierda);

            // Label de estadísticas
            lblEstadisticas = new Label();
            lblEstadisticas.Text = "Imágenes cargadas: 0";
            lblEstadisticas.Location = new Point(30, 420);
            lblEstadisticas.Size = new Size(250, 40);
            lblEstadisticas.Font = new Font("Arial", 10, FontStyle.Bold);
            lblEstadisticas.ForeColor = Color.DarkGreen;
            this.Controls.Add(lblEstadisticas);

            // Diálogos
            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Multiselect = true;

            saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|BMP Image|*.bmp";

            folderBrowserDialog = new FolderBrowserDialog();

            // Cargar imágenes existentes
            CargarImagenesExistentes();
        }

        private void CrearCarpetaImagenes()
        {
            if (!Directory.Exists(carpetaImagenes))
                Directory.CreateDirectory(carpetaImagenes);
        }

        private void CargarImagenesExistentes()
        {
            listBoxImagenes.Items.Clear();
            imagenesCargadas.Clear();

            string[] archivos = Directory.GetFiles(carpetaImagenes, "*.*", SearchOption.AllDirectories)
                .Where(archivo => archivo.ToLower().EndsWith(".jpg") ||
                                 archivo.ToLower().EndsWith(".jpeg") ||
                                 archivo.ToLower().EndsWith(".png") ||
                                 archivo.ToLower().EndsWith(".bmp") ||
                                 archivo.ToLower().EndsWith(".gif")).ToArray();

            foreach (string archivo in archivos)
            {
                string nombre = Path.GetFileName(archivo);
                listBoxImagenes.Items.Add(nombre);
                imagenesCargadas.Add(archivo);
            }

            ActualizarEstadisticas();
        }

        private void BtnCargarImagen_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string archivo in openFileDialog.FileNames)
                {
                    try
                    {
                        string nombreArchivo = Path.GetFileName(archivo);
                        string destino = Path.Combine(carpetaImagenes, nombreArchivo);

                        // Si el archivo ya existe, agregar número
                        if (File.Exists(destino))
                        {
                            string nombreSinExtension = Path.GetFileNameWithoutExtension(archivo);
                            string extension = Path.GetExtension(archivo);
                            int contador = 1;

                            do
                            {
                                destino = Path.Combine(carpetaImagenes, $"{nombreSinExtension}_{contador}{extension}");
                                contador++;
                            } while (File.Exists(destino));
                        }

                        File.Copy(archivo, destino, true);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar imagen: {ex.Message}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                CargarImagenesExistentes();
                MessageBox.Show("Imágenes cargadas exitosamente!", "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnGuardarImagen_Click(object sender, EventArgs e)
        {
            if (pictureBoxImagen.Image != null)
            {
                saveFileDialog.FileName = $"imagen_editada_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBoxImagen.Image.Save(saveFileDialog.FileName);
                        MessageBox.Show("Imagen guardada exitosamente!", "Éxito",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar imagen: {ex.Message}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("No hay imagen para guardar", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminarImagen_Click(object sender, EventArgs e)
        {
            if (listBoxImagenes.SelectedItems.Count > 0)
            {
                var resultado = MessageBox.Show($"¿Eliminar {listBoxImagenes.SelectedItems.Count} imagen(es) seleccionada(s)?",
                                              "Confirmar eliminación",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    foreach (string item in listBoxImagenes.SelectedItems)
                    {
                        string archivo = Path.Combine(carpetaImagenes, item.ToString());
                        if (File.Exists(archivo))
                        {
                            File.Delete(archivo);
                        }
                    }
                    CargarImagenesExistentes();
                    pictureBoxImagen.Image = null;
                }
            }
            else
            {
                MessageBox.Show("Selecciona una imagen para eliminar", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnFiltroBN_Click(object sender, EventArgs e)
        {
            if (pictureBoxImagen.Image != null)
            {
                imagenActual = AplicarFiltroBlancoNegro(pictureBoxImagen.Image);
                pictureBoxImagen.Image = imagenActual;
            }
        }

        private void BtnFiltroSepia_Click(object sender, EventArgs e)
        {
            if (pictureBoxImagen.Image != null)
            {
                imagenActual = AplicarFiltroSepia(pictureBoxImagen.Image);
                pictureBoxImagen.Image = imagenActual;
            }
        }

        private void BtnRotarDerecha_Click(object sender, EventArgs e)
        {
            if (pictureBoxImagen.Image != null)
            {
                imagenActual.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBoxImagen.Image = imagenActual;
            }
        }

        private void BtnRotarIzquierda_Click(object sender, EventArgs e)
        {
            if (pictureBoxImagen.Image != null)
            {
                imagenActual.RotateFlip(RotateFlipType.Rotate270FlipNone);
                pictureBoxImagen.Image = imagenActual;
            }
        }

        private void ListBoxImagenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxImagenes.SelectedIndex >= 0)
            {
                string archivoSeleccionado = imagenesCargadas[listBoxImagenes.SelectedIndex];
                try
                {
                    imagenActual = Image.FromFile(archivoSeleccionado);
                    pictureBoxImagen.Image = imagenActual;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar imagen: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Image AplicarFiltroBlancoNegro(Image imagenOriginal)
        {
            Bitmap bmp = new Bitmap(imagenOriginal);
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    int escalaGris = (int)((pixel.R * 0.3) + (pixel.G * 0.59) + (pixel.B * 0.11));
                    bmp.SetPixel(x, y, Color.FromArgb(pixel.A, escalaGris, escalaGris, escalaGris));
                }
            }
            return bmp;
        }

        private Image AplicarFiltroSepia(Image imagenOriginal)
        {
            Bitmap bmp = new Bitmap(imagenOriginal);
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    int r = (int)((pixel.R * 0.393) + (pixel.G * 0.769) + (pixel.B * 0.189));
                    int g = (int)((pixel.R * 0.349) + (pixel.G * 0.686) + (pixel.B * 0.168));
                    int b = (int)((pixel.R * 0.272) + (pixel.G * 0.534) + (pixel.B * 0.131));

                    r = Math.Min(255, r);
                    g = Math.Min(255, g);
                    b = Math.Min(255, b);

                    bmp.SetPixel(x, y, Color.FromArgb(pixel.A, r, g, b));
                }
            }
            return bmp;
        }

        private void ActualizarEstadisticas()
        {
            lblEstadisticas.Text = $"Imágenes cargadas: {listBoxImagenes.Items.Count}\n" +
                                 $"Carpeta: {carpetaImagenes}";
        }

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}