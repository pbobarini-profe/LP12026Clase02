using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase02
{
    //Poblar el DropDownList con los nombres de los diferentes usuarios que comentaron (1 solo comentario por usuario)
    //Al seleccionar un usuario, mostrar su comentario

    public partial class FormularioBusqueda : System.Web.UI.Page
    {
        protected void Page_OnInit(object sender, EventArgs e)
        {
   
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                PoblarDropDownList();
            }
        }

        private void PoblarDropDownList()
        {
            string ruta = Server.MapPath("Archivo.txt");
            if (File.Exists(ruta))
            {
                DropDownList1.Items.Clear();
                string[] texto = File.ReadAllLines(ruta);
                int contador = 0;
                foreach (string linea in texto)
                {
                    string nombre = string.Empty;
                    contador = contador + 1;
                    if (contador % 3 == 0 && contador > 2)
                    {
                        nombre = texto[contador - 3];
                        DropDownList1.Items.Add(nombre);
                    }
                }

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            List<Comentarios> comentarios = new List<Comentarios>();
            string ruta = Server.MapPath("Archivo.txt");
            if (File.Exists(ruta))
            {
                StreamReader streamReader = new StreamReader(ruta);
                string[] texto = streamReader.ReadToEnd().Split('\n');
                streamReader.Close();
                int contador = 0;
                foreach (string linea in texto)
                {
                    contador++;
                    if (contador % 3 == 0)
                    {
                        Comentarios comentario = new Comentarios
                        {
                            Nombre = texto[contador - 3],
                            FechaNacimiento = texto[contador - 2],
                            Comentario = texto[contador - 1]
                        };
                        comentarios.Add(comentario);
                    }
                }
                Comentarios comentario1 = comentarios.FirstOrDefault(c => c.Nombre == DropDownList1.Text);
                if (comentario1 != null)
                {
                    Label1.Text = ($"<p>{comentario1.Comentario}</p>");
                }
                //foreach (Comentarios comentario in comentarios)
                //{
                //    if (comentario.Nombre == DropDownList1.Text)
                //    {
                //        Label1.Text = ($"<p>{comentario.Comentario}</p>");
                //    }
                //}
            }
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {

        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<Comentarios> comentarios = new List<Comentarios>();
            string ruta = Server.MapPath("Archivo.txt");

            if (File.Exists(ruta))
            {
                string[] lines = File.ReadAllLines(ruta);
                for (int i = 0; i + 2 < lines.Length; i += 3)
                {
                    string nombre = (lines[i] ?? string.Empty).Trim();
                    string fecha = (lines[i + 1] ?? string.Empty).Trim();
                    string textoComentario = (lines[i + 2] ?? string.Empty).Trim();

                    Comentarios comentario = new Comentarios
                    {
                        Nombre = nombre,
                        FechaNacimiento = fecha,
                        Comentario = textoComentario
                    };
                    comentarios.Add(comentario);
                }

                Comentarios comentario1 = comentarios.FirstOrDefault(c => string.Equals(c.Nombre, DropDownList1.SelectedValue, StringComparison.OrdinalIgnoreCase));
                if (comentario1 != null)
                {
                    Label1.Text = ($"<p>{comentario1.Comentario}</p>");
                }
            }

        }
    }
}