using iTextSharp.text;
using iTextSharp.text.pdf;
using RegistroAgua.Models;
using System;
using System.IO;
using System.Windows.Forms;

namespace RegistroAgua.Bussines
{
    internal class GeneradorPDF
    {
        public static void GenerarPDF(factura fac, decimal efectivo, decimal cambio, string estado)
        {
            try
            {
                string rutaCarpeta = @"C:\FacturasPDF";
                if (!Directory.Exists(rutaCarpeta))
                    Directory.CreateDirectory(rutaCarpeta);

                string rutaArchivo = Path.Combine(rutaCarpeta, $"Factura_{fac.id_factura:D6}.pdf");

                using (FileStream stream = new FileStream(rutaArchivo, FileMode.Create))
                {
                    Document pdfDoc = new Document(PageSize.A6, 10f, 10f, 10f, 10f);
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();

                    // Cargar imagen de marca de agua
                    string rutaImagen = @"C:\FacturasPDF\LinderoComprimida.jpg"; // Ruta de tu logo o imagen
                    if (File.Exists(rutaImagen))
                    {
                        iTextSharp.text.Image marca = iTextSharp.text.Image.GetInstance(rutaImagen);
                        marca.SetAbsolutePosition(30, 100); // Ajusta posición (X,Y)
                        marca.ScaleToFit(250, 250); // Tamaño dentro del A6
                        marca.Alignment = Element.ALIGN_CENTER;

                        // Transparencia / opacidad (si está soportada)
                        PdfContentByte canvas = writer.DirectContentUnder;
                        PdfGState state = new PdfGState
                        {
                            FillOpacity = 0.1f,  // Transparencia al 10%
                            StrokeOpacity = 0.1f
                        };
                        canvas.SaveState();
                        canvas.SetGState(state);
                        canvas.AddImage(marca);
                        canvas.RestoreState();
                    }

                    // Luego continúa el contenido de la factura como antes ↓↓↓

                    Font fontTitle = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
                    Font fontBold = new Font(Font.FontFamily.HELVETICA, 9, Font.BOLD);
                    Font fontNormal = new Font(Font.FontFamily.HELVETICA, 12);

                    Paragraph header = new Paragraph("JUNTA DE AGUA POTABLE\n", fontTitle);
                    header.Alignment = Element.ALIGN_CENTER;
                    pdfDoc.Add(header);

                    Paragraph sub = new Paragraph("Comunidad 'El Lindero'\nDirección: Ambato-Pilahuin, Ecuador\nTel: 0999999999\n(PAGADO)\n\n", fontNormal);
                    sub.Alignment = Element.ALIGN_CENTER;
                    pdfDoc.Add(sub);

                    

                    pdfDoc.Add(new Paragraph("-----------------------------------------", fontNormal));

                    Paragraph datos = new Paragraph();
                    datos.Font = fontNormal;
                    datos.Alignment = Element.ALIGN_LEFT;
                    datos.Add($"Factura N°: {fac.id_factura:D6}\n");
                    datos.Add($"Cliente: {fac.num_ced}\n");
                    datos.Add($"Fecha Papo: {fac.fecha_emision:yyyy-MM-dd}\n");
                    datos.Add($"Fecha Max. Pago: {fac.fecha_vencimiento:yyyy-MM-dd}\n");
                    datos.Add($"Estado: {estado}\n");
                    pdfDoc.Add(datos);

                    pdfDoc.Add(new Paragraph("-----------------------------------------", fontNormal));

                    Paragraph valores = new Paragraph();
                    valores.Font = fontNormal;
                    valores.Alignment = Element.ALIGN_LEFT;
                    valores.Add($"Valor     : ${fac.valor:F2}\n");
                    valores.Add($"Mora      : ${fac.mora:F2}\n");
                    valores.Add($"TOTAL     : ${fac.total:F2}\n");
                    pdfDoc.Add(valores);

                    pdfDoc.Add(new Paragraph("-----------------------------------------", fontNormal));

                    Paragraph pago = new Paragraph();
                    pago.Font = fontNormal;
                    pago.Alignment = Element.ALIGN_LEFT;
                    pago.Add($"Efectivo  : ${efectivo:F2}\n");
                    pago.Add($"Cambio    : ${cambio:F2}\n");
                    pdfDoc.Add(pago);

                    pdfDoc.Add(new Paragraph("-----------------------------------------", fontNormal));

                    Paragraph gracias = new Paragraph("¡Gracias por su pago!\n", fontBold);
                    gracias.Alignment = Element.ALIGN_CENTER;
                    pdfDoc.Add(gracias);

                    Paragraph pie = new Paragraph("Atendido por: Directiva", fontNormal);
                    pie.Alignment = Element.ALIGN_CENTER;
                    pdfDoc.Add(pie);

                    pdfDoc.Close();
                }

                MessageBox.Show("Factura PDF generada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar PDF: " + ex.Message);
            }
        }




        public static void ExportarFacturaCompleta(
    //DataGridView dgv,
    string rutaArchivo,
    string cedula,
    string cliente,
    string fecha,
    string total,
    string estado,
    string efectivo,
    string cambio)
        {
            try
            {
                Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
                PdfWriter.GetInstance(pdfDoc, new FileStream(rutaArchivo, FileMode.Create));
                pdfDoc.Open();

                Font tituloFont = new Font(Font.FontFamily.HELVETICA, 16, Font.BOLD);
                Font textoFont = new Font(Font.FontFamily.HELVETICA, 11, Font.NORMAL);

                // Título
                Paragraph titulo = new Paragraph("Factura Detallada", tituloFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                pdfDoc.Add(titulo);
                pdfDoc.Add(new Chunk("\n"));

                // Información desde TextBox y Label
                pdfDoc.Add(new Paragraph($"Cédula: {cedula}", textoFont));
                pdfDoc.Add(new Paragraph($"Cliente: {cliente}", textoFont));
                pdfDoc.Add(new Paragraph($"Fecha: {fecha}", textoFont));
                pdfDoc.Add(new Paragraph($"Total: ${total}", textoFont));
                pdfDoc.Add(new Paragraph($"Estado: {estado}", textoFont));
                pdfDoc.Add(new Paragraph($"Efectivo: ${efectivo}", textoFont));
                pdfDoc.Add(new Paragraph($"cambioko: {cambio}", textoFont));
                pdfDoc.Add(new Chunk("\n"));

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el PDF: " + ex.Message);
            }
        }

    }
}
