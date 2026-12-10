using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private sealed record IconoMenuOriginal(string Clave, int Indice, Image Imagen);
        private readonly Dictionary<ToolStripMenuItem,IconoMenuOriginal> originalesMenu = new();
        private readonly Dictionary<ToolStripMenuItem,Bitmap> personalizadosMenu = new();
        private static string RutaPreferenciasIconos => IconosPersonalizadosVentana.Ruta;
        private IEnumerable<(ToolStripMenuItem Item,string Ruta,string Grupo)> EnumerarMenus(ToolStripItemCollection items, string padre = "", string grupo = "")
        {
            foreach (ToolStripMenuItem item in items.OfType<ToolStripMenuItem>())
            {
                string nombre = item.Text.Replace("&", "");
                string ruta = padre.Length == 0 ? nombre : padre + " > " + nombre;
                string categoria = grupo.Length == 0 ? nombre : grupo;
                if (!string.IsNullOrEmpty(item.Name)) yield return (item,ruta,categoria);
                foreach (var sub in EnumerarMenus(item.DropDownItems,ruta,categoria)) yield return sub;
            }
        }
        private void AplicarIconosPersonalizados()
        {
            var preferencias = PreferenciasIconos.Cargar(RutaPreferenciasIconos);
            IconosPersonalizadosVentana.Aplicar(this, preferencias);
            AplicarIconosBotones(preferencias);
            foreach (var (item, _, _) in EnumerarMenus(menuStrip1.Items))
            {
                if (!originalesMenu.ContainsKey(item)) originalesMenu[item] = new(item.ImageKey, item.ImageIndex, item.ImageKey.Length == 0 && item.ImageIndex < 0 ? item.Image : null);
                if (personalizadosMenu.Remove(item, out var anterior))
                {
                    var original = originalesMenu[item]; item.Image = null;
                    if (!string.IsNullOrEmpty(original.Clave)) item.ImageKey = original.Clave;
                    else if (original.Indice >= 0) item.ImageIndex = original.Indice;
                    else item.Image = original.Imagen;
                    anterior.Dispose();
                }
                if (preferencias.TryGetValue(item.Name,out var clave) && FrmGestorIconos.ImagenRecurso(clave) is Bitmap imagen)
                {
                    item.Image = imagen; personalizadosMenu[item] = imagen;
                }
            }
        }
        private void AbrirGestorIconos()
        {
            var destinos = new List<FrmGestorIconos.Destino>();
            foreach (var (item, ruta, grupo) in EnumerarMenus(menuStrip1.Items))
            {
                if (!originalesMenu.TryGetValue(item,out var original)) original = new(item.ImageKey,item.ImageIndex,item.Image);
                Image imagen = original.Imagen;
                var imagenes = item.Owner?.ImageList;
                if (imagenes != null && !string.IsNullOrEmpty(original.Clave) && imagenes.Images.ContainsKey(original.Clave)) imagen = imagenes.Images[original.Clave];
                else if (imagenes != null && original.Indice >= 0 && original.Indice < imagenes.Images.Count) imagen = imagenes.Images[original.Indice];
                destinos.Add(new(item.Name,ruta,grupo,imagen));
            }
            var imagenesPropias = new List<Image>();
            try
            {
                foreach (var ventana in DestinosIconos.Ventanas)
                {
                    var imagen = IconosPersonalizadosVentana.ImagenOriginal(ventana);
                    if (imagen != null) imagenesPropias.Add(imagen);
                    destinos.Add(new(DestinosIconos.IdVentana(ventana.Tipo), ventana.Nombre, "Ventanas", imagen));
                }
                foreach (var (boton, nombre) in EnumerarBotonesPrincipales())
                {
                    var original = ObtenerOriginalBoton(boton);
                    var destino = DestinosIconos.BotonesPrincipales.First(d => d.Control == boton.Name);
                    var imagen = FrmGestorIconos.ImagenRecurso(destino.IconoPredeterminado);
                    if (imagen != null) imagenesPropias.Add(imagen);
                    destinos.Add(new(DestinosIconos.IdBoton(nameof(FrmAOgodot), boton.Name), nombre, "Botones principales", imagen ?? original.Imagen));
                }
                foreach (var destino in DestinosIconos.BotonesSecundarios)
                    destinos.Add(new(destino.Id, destino.Formulario + " > " + destino.Nombre, "Botones secundarios", null));
                using var gestor = new FrmGestorIconos(destinos,RutaPreferenciasIconos,config.ModoOscuro);
                DialogResult resultado;
                bool principalVisible = Visible;
                try
                {
                    gestor.StartPosition = FormStartPosition.CenterScreen;
                    gestor.ShowInTaskbar = true;
                    Hide();
                    resultado = gestor.ShowDialog(this);
                }
                finally
                {
                    if (principalVisible && !IsDisposed && !Disposing)
                    {
                        Show();
                        Activate();
                    }
                }
                if (resultado == DialogResult.OK)
                {
                    AplicarIconosPersonalizados();
                    var preferencias = PreferenciasIconos.Cargar(RutaPreferenciasIconos);
                    foreach (Form ventana in Application.OpenForms.Cast<Form>().ToArray())
                        if (ventana != this && ventana != graficaIntegrada) IconosPersonalizadosVentana.Aplicar(ventana, preferencias);
                    if (graficaIntegrada != null) IconosPersonalizadosVentana.Aplicar(graficaIntegrada, preferencias);
                }
            }
            finally { foreach (var imagen in imagenesPropias) imagen.Dispose(); }
        }
    }
}
