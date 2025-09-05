using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Arreglobjetos
{
    class Acciones
    {
        Autos a = new Autos();
        Autos[] arregloautos;

        public void Agregar()
        {
            Console.Clear();
            Console.WriteLine("Numero de autos a agregar");
            int n = Convert.ToInt32(Console.ReadLine());
            arregloautos = new Autos[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nombre");
                a.Nombre = Console.ReadLine();
                Console.WriteLine("Marca");
                a.Marca = Console.ReadLine();
                Console.WriteLine("Modelo");
                a.Modelo = Console.ReadLine();
                Console.WriteLine("Litros");
                a.Litros = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Costo");
                a.Costo = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Año");
                a.Anio = Convert.ToInt32(Console.ReadLine());

                arregloautos[i] = new Autos(a.Nombre, a.Marca, a.Modelo, a.Litros, a.Costo, a.Anio);
            }
        }
        public void Mostrar()
        {
            Console.Clear();
            foreach (var autos in arregloautos)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"Nombre: {autos.Nombre}\nMarca: {autos.Marca}\nModelo: {autos.Modelo}" +
                    $"\nLitros: {autos.Litros}\nCosto:{autos.Costo} \nAño: {autos.Anio}");
                Console.WriteLine("----------------------------------");
            }

        }
        public void ContarAutos()
        {
            Console.Clear();
            Console.WriteLine($"Total autos: {arregloautos.Length}");
        }
        public void ContarLitros()
        {
            Console.Clear();
            double suma = 0;
            for (int i = 0; i < arregloautos.Length; i++)
            {
                suma += arregloautos[i].Litros;
            }
            Console.WriteLine($"Total de litros: {suma}");
        }

        public void CostoTotal()
        {
            Console.Clear();
            double suma = 0;
            for (int i = 0; i < arregloautos.Length; i++)
            {
                suma += arregloautos[i].Costo;
            }
            Console.WriteLine($"Costo total: {suma}");
        }
        public void AnioMayorA2000()
        {
            Console.Clear();
            int contador = 0;
            for (int i = 0; i < arregloautos.Length; i++)
            {
                if (arregloautos[i].Anio > 2000)
                {
                    contador++;
                }
            }
            Console.WriteLine($"Autos con año mayor a 2000: {contador}");
        }



        public void Exportar()
        {
            // Ruta para guardar el archivo en "Mis Documentos"
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "autos.xlsx");

            if (arregloautos == null || arregloautos.Length == 0)
            {
                Console.WriteLine("No hay datos de autos para exportar.");
                return;
            }

            // Verifica si el archivo ya existe y, si es necesario, pide confirmación para sobrescribirlo
            if (File.Exists(filePath))
            {
                Console.WriteLine($"El archivo ya existe en {filePath}. ¿Deseas sobrescribirlo? (s/n)");
                string respuesta = Console.ReadLine();
                if (respuesta.ToLower() != "s")
                {
                    Console.WriteLine("Operación cancelada.");
                    return;
                }
            }

            try
            {
                // Asegúrate de que el directorio exista antes de intentar guardar el archivo
                string directoryPath = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directoryPath))
                {
                    Console.WriteLine("El directorio no existe. Creando directorio...");
                    Directory.CreateDirectory(directoryPath);
                }

                // Crear un archivo SpreadsheetDocument
                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
                {
                    // Agregar un WorkbookPart
                    WorkbookPart workbookpart = spreadsheetDocument.AddWorkbookPart();
                    workbookpart.Workbook = new Workbook();

                    // Agregar un WorksheetPart
                    WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    // Obtener el SheetData
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                    // Crear la fila de encabezados
                    Row headerRow = new Row();
                    headerRow.Append(
                        CreateCell("Nombre"),
                        CreateCell("Marca"),
                        CreateCell("Modelo"),
                        CreateCell("Litros"),
                        CreateCell("Costo"),
                        CreateCell("Anio")
                    );
                    sheetData.Append(headerRow);

                    // Recorrer el arreglo y agregar una fila por cada auto
                    foreach (var auto in arregloautos)
                    {
                        Row dataRow = new Row();
                        dataRow.Append(
                            CreateCell(auto.Nombre),
                            CreateCell(auto.Marca),
                            CreateCell(auto.Modelo),
                            CreateCell(auto.Litros.ToString()),
                            CreateCell(auto.Costo.ToString()),
                            CreateCell(auto.Anio.ToString())
                        );
                        sheetData.Append(dataRow);
                    }

                    // Agregar las hojas al libro
                    Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());

                    // Agregar una hoja nueva
                    Sheet sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Autos" };
                    sheets.Append(sheet);

                    workbookpart.Workbook.Save();
                }

                Console.WriteLine($"Datos exportados exitosamente a: {filePath}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Error: No tienes permisos suficientes para guardar el archivo en esta ubicación.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error de E/S: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }
        }

        private Cell CreateCell(string text)
        {
            Cell cell = new Cell();
            cell.DataType = CellValues.String;
            cell.CellValue = new CellValue(text);
            return cell;
        }
    }
}


