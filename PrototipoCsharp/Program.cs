using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using MedIALocal.Models;
using MedIALocal.Services;

namespace MedIALocal
{
    class Program
    {
        private static readonly OllamaService _ollamaService = new();
        private static readonly List<TriageResult> _historial = new();

        static async Task Main(string[] args)
        {
            Console.Title = "MedIA-Local | Sebastián Alexander Luciano Aquino (MT-2024-00100) - UFHEC";
            
            while (true)
            {
                try { Console.Clear(); } catch { }
                DibujarEncabezado();

                bool isConnected = await _ollamaService.IsOllamaRunningAsync();
                MostrarEstadoConexion(isConnected);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  === MENÚ PRINCIPAL DE OPERACIONES ===");
                Console.ResetColor();
                Console.WriteLine("  [1] Realizar Triaje Médico en Tiempo Real (Ingreso Manual)");
                Console.WriteLine("  [2] Cargar Expediente de Paciente desde Archivo (.txt / RAG)");
                Console.WriteLine("  [3] Comparar las 4 Técnicas de Prompt Engineering");
                Console.WriteLine("  [4] Verificar Estado de Ollama Local y Modelos");
                Console.WriteLine("  [5] Ver Historial de Consultas y Exportar Reportes");
                Console.WriteLine("  [6] Salir del Sistema");
                Console.WriteLine();
                Console.Write("  Seleccione una opción [1-6]: ");

                string opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        await RealizarTriajeManualAsync();
                        break;
                    case "2":
                        await CargarExpedienteArchivoAsync();
                        break;
                    case "3":
                        await CompararTecnicasPromptingAsync();
                        break;
                    case "4":
                        await MostrarDetallesOllamaAsync();
                        break;
                    case "5":
                        ExportarEHistorial();
                        break;
                    case "6":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\n  ¡Gracias por utilizar MedIA-Local! Cerrando sesión...\n");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n  Opción no válida. Presione cualquier tecla para continuar.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void DibujarEncabezado()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
 ┌────────────────────────────────────────────────────────────────────────┐
 │   __  __ EdI    _        _                 _                           │
 │  |  \/  | ___  __| ||_  / \   ___  ___ __| |                          │
 │  | |\/| |/ _ \/ _` | || / _ \ / __|/ __/ _` |                          │
 │  | |  | |  __/ (_| | || / ___ \\__ \ (_| (_| |                          │
 │  |_|  |_|\___|\__,_|_||/_/   \_\___/\___\__,_|                         │
 │                                                                        │
 │   SISTEMA DE TRIAJE MÉDICO E INTELIGENCIA ARTIFICIAL LOCAL (OLLAMA)    │
 │   Desarrollado por: Sebastián Alexander Luciano Aquino (MT-2024-00100) │
 │   Docente: Prof. Luis Javiel Fortuna Uribe | Campus Metropolitano UFHEC │
 └────────────────────────────────────────────────────────────────────────┘");
            Console.ResetColor();
        }

        private static void MostrarEstadoConexion(bool isConnected)
        {
            Console.Write("  ESTADO DEL SERVIDOR OLLAMA: ");
            if (isConnected)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[CONECTADO] (http://localhost:11434)");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("[MODO SIMULACION ACTIVO] (Servidor Ollama no detectado)");
            }
            Console.ResetColor();
            Console.WriteLine(new string('-', 74));
            Console.WriteLine();
        }

        private static async Task RealizarTriajeManualAsync()
        {
            try { Console.Clear(); } catch { }
            DibujarEncabezado();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---> MÓDULO 1: TRIAJE MÉDICO EN TIEMPO REAL\n");
            Console.ResetColor();

            var paciente = new PatientData();

            Console.Write("  Nombre del Paciente [Default: Juan Pérez]: ");
            string nombre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nombre)) paciente.Nombre = nombre;

            Console.Write("  Edad [Default: 52]: ");
            if (int.TryParse(Console.ReadLine(), out int edad)) paciente.Edad = edad;

            Console.Write("  Género [Default: Masculino]: ");
            string genero = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(genero)) paciente.Genero = genero;

            Console.Write("  Síntoma Principal / Motivo de Consulta: ");
            string sintoma = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(sintoma)) paciente.SintomaPrincipal = sintoma;

            Console.Write("  Tiempo de Evolución [ej. 1 hora, 2 días]: ");
            string duracion = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(duracion)) paciente.Duracion = duracion;

            Console.Write("  Signos Vitales [PA, FC, SpO2, Temp]: ");
            string signos = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(signos)) paciente.SignosVitales = signos;

            Console.Write("  Antecedentes Médicos (HTA, Diabetes, Alergias): ");
            string antecedentes = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(antecedentes)) paciente.Antecedentes = antecedentes;

            PromptTechnique tecnica = SeleccionarTecnicaPrompting();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n  [i] Procesando evaluación clínica con la IA Local...");
            Console.ResetColor();

            var resultado = await _ollamaService.ExecuteTriageAsync(paciente, tecnica);
            _historial.Add(resultado);

            MostrarResultadoTriaje(resultado);
        }

        private static async Task CargarExpedienteArchivoAsync()
        {
            try { Console.Clear(); } catch { }
            DibujarEncabezado();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---> MÓDULO 2: CARGA DE EXPEDIENTE DESDE ARCHIVO (.TXT / RAG)\n");
            Console.ResetColor();

            string ruta1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "paciente_ejemplo_1.txt");
            string ruta2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "paciente_ejemplo_2.txt");
            string ruta3 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "paciente_ejemplo_3.txt");

            if (!File.Exists(ruta1))
            {
                ruta1 = Path.Combine(Directory.GetCurrentDirectory(), "Data", "paciente_ejemplo_1.txt");
                ruta2 = Path.Combine(Directory.GetCurrentDirectory(), "Data", "paciente_ejemplo_2.txt");
                ruta3 = Path.Combine(Directory.GetCurrentDirectory(), "Data", "paciente_ejemplo_3.txt");
            }

            Console.WriteLine("  Seleccione el expediente a cargar:");
            Console.WriteLine($"  [1] Expediente 1: Emergencia Cardíaca ({Path.GetFileName(ruta1)})");
            Console.WriteLine($"  [2] Expediente 2: Atención Ambulatoria ({Path.GetFileName(ruta2)})");
            Console.WriteLine($"  [3] Expediente 3: Sepsis / Insuficiencia Respiratoria Aguda ({Path.GetFileName(ruta3)})");
            Console.WriteLine("  [4] Ingresar ruta personalizada de archivo .txt");
            Console.Write("  Opción [1-4]: ");

            string opt = Console.ReadLine()?.Trim();
            string rutaSeleccionada = opt switch
            {
                "1" => ruta1,
                "2" => ruta2,
                "3" => ruta3,
                "4" => SolicitarRutaPersonalizada(),
                _ => ruta1
            };

            if (!File.Exists(rutaSeleccionada))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n  Error: No se encontró el archivo en '{rutaSeleccionada}'.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            string contenidoExpediente = File.ReadAllText(rutaSeleccionada);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  --- CONTENIDO DETECTADO EN EL EXPEDIENTE ---");
            Console.WriteLine(contenidoExpediente.Length > 300 ? contenidoExpediente[..300] + "..." : contenidoExpediente);
            Console.ResetColor();

            var paciente = new PatientData
            {
                Nombre = "Paciente de Expediente Adjunto",
                SintomaPrincipal = "Ver documento adjunto",
                ContextoDocumento = contenidoExpediente
            };

            PromptTechnique tecnica = SeleccionarTecnicaPrompting();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n  [i] Analizando expediente completo con Ollama IA...");
            Console.ResetColor();

            var resultado = await _ollamaService.ExecuteTriageAsync(paciente, tecnica);
            _historial.Add(resultado);

            MostrarResultadoTriaje(resultado);
        }

        private static string SolicitarRutaPersonalizada()
        {
            Console.Write("  Ingrese la ruta completa del archivo .txt: ");
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        private static async Task CompararTecnicasPromptingAsync()
        {
            try { Console.Clear(); } catch { }
            DibujarEncabezado();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---> MÓDULO 3: COMPARATIVO EN TIEMPO REAL DE LAS 4 TÉCNICAS DE PROMPTING\n");
            Console.ResetColor();

            var pacientePrueba = new PatientData
            {
                Nombre = "Carlos Mendoza (Prueba Benchmark)",
                Edad = 58,
                Genero = "Masculino",
                SintomaPrincipal = "Dolor retroesternal opresivo intenso irradiado a mandíbula y diaforesis",
                Duracion = "40 minutos",
                SignosVitales = "PA: 165/102, FC: 112 bpm, SpO2: 92%, Temp: 36.6°C",
                Antecedentes = "Hipertensión, Tabaquismo, Diabetes Tipo 2"
            };

            Console.WriteLine("  Ejecutando evaluación con las 4 técnicas secuenciales:\n");

            foreach (PromptTechnique tech in Enum.GetValues(typeof(PromptTechnique)))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  [>] PROBANDO TÉCNICA {((int)tech)}: {tech.ToString().ToUpper()}");
                Console.ResetColor();

                var res = await _ollamaService.ExecuteTriageAsync(pacientePrueba, tech);
                _historial.Add(res);

                Console.ForegroundColor = res.CodigoColor switch
                {
                    "ROJO" => ConsoleColor.Red,
                    "AMARILLO" => ConsoleColor.Yellow,
                    _ => ConsoleColor.Green
                };
                Console.WriteLine($"      Resultado: {res.NivelPrioridad} | Tiempo: {res.TiempoProcesamientoSegundos}s");
                Console.ResetColor();
                Console.WriteLine("      Muestra de respuesta:");
                string snippet = res.RespuestaRawIA.Length > 180 ? res.RespuestaRawIA[..180].Replace("\n", " ") + "..." : res.RespuestaRawIA.Replace("\n", " ");
                Console.WriteLine($"      \"{snippet}\"\n");
            }

            Console.WriteLine("  Presione cualquier tecla para regresar al menú...");
            Console.ReadKey();
        }

        private static async Task MostrarDetallesOllamaAsync()
        {
            try { Console.Clear(); } catch { }
            DibujarEncabezado();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---> MÓDULO 4: DIAGNÓSTICO DEL SERVIDOR OLLAMA LOCAL\n");
            Console.ResetColor();

            bool isConnected = await _ollamaService.IsOllamaRunningAsync();
            if (isConnected)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  [OK] Servidor Ollama detectado activamente en http://localhost:11434");
                Console.ResetColor();

                var modelos = await _ollamaService.GetAvailableModelsAsync();
                Console.WriteLine("\n  Modelos LLM locales instalados:");
                foreach (var m in modelos)
                {
                    Console.WriteLine($"   - {m}");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [AVISO] Servidor Ollama no detectado en ejecución.");
                Console.WriteLine("  Para habilitar el procesamiento en GPU/CPU local real:");
                Console.WriteLine("   1. Instala Ollama desde https://ollama.com");
                Console.WriteLine("   2. Ejecuta en consola: 'ollama run llama3'");
                Console.WriteLine("   3. El prototipo cambiará automáticamente de Modo Simulación a Conexión Real.");
                Console.ResetColor();
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private static void ExportarEHistorial()
        {
            try { Console.Clear(); } catch { }
            DibujarEncabezado();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---> MÓDULO 5: HISTORIAL Y EXPORTACIÓN DE REPORTES\n");
            Console.ResetColor();

            if (_historial.Count == 0)
            {
                Console.WriteLine("  No hay evaluaciones en el historial de esta sesión.");
            }
            else
            {
                Console.WriteLine($"  Se han realizado {_historial.Count} evaluaciones en esta sesión:\n");
                for (int i = 0; i < _historial.Count; i++)
                {
                    var h = _historial[i];
                    Console.WriteLine($"  [{i + 1}] ID: {h.Id} | Paciente: {h.Paciente.Nombre} | Técnica: {h.TecnicaUsada} | Prioridad: {h.NivelPrioridad}");
                }

                string reportesDir = Path.Combine(Directory.GetCurrentDirectory(), "ReportesGuardados");
                Directory.CreateDirectory(reportesDir);

                string jsonPath = Path.Combine(reportesDir, $"historial_triaje_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                string jsonContent = JsonSerializer.Serialize(_historial, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonPath, jsonContent);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n  [OK] Historial exportado exitosamente en:");
                Console.WriteLine($"    {jsonPath}");
                Console.ResetColor();
            }

            Console.WriteLine("\n  Presione cualquier tecla para regresar...");
            Console.ReadKey();
        }

        private static PromptTechnique SeleccionarTecnicaPrompting()
        {
            Console.WriteLine("\n  Seleccione la Técnica de Prompt Engineering a aplicar:");
            Console.WriteLine("  [1] Role / System Prompting (Definición de rol de médico de triaje)");
            Console.WriteLine("  [2] Few-Shot Prompting (Ejemplos guiados de casos clínicos)");
            Console.WriteLine("  [3] Chain-of-Thought (Razonamiento analítico paso a paso)");
            Console.WriteLine("  [4] Structured Output (Extracción estricta en formato JSON)");
            Console.Write("  Selección [1-4, Default: 3 (CoT)]: ");

            string tOpt = Console.ReadLine()?.Trim();
            return tOpt switch
            {
                "1" => PromptTechnique.RoleSystemPrompt,
                "2" => PromptTechnique.FewShotPrompt,
                "3" => PromptTechnique.ChainOfThought,
                "4" => PromptTechnique.StructuredJson,
                _ => PromptTechnique.ChainOfThought
            };
        }

        private static void MostrarResultadoTriaje(TriageResult res)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ══════════════════════════════════════════════════════════════════════");
            Console.WriteLine("  RESULTADO DE LA EVALUACIÓN DE IA LOCAL (MedIA-Local)");
            Console.WriteLine("  ══════════════════════════════════════════════════════════════════════");
            Console.ResetColor();

            Console.Write("  NIVEL DE PRIORIDAD: ");
            Console.ForegroundColor = res.CodigoColor switch
            {
                "ROJO" => ConsoleColor.Red,
                "AMARILLO" => ConsoleColor.Yellow,
                _ => ConsoleColor.Green
            };
            Console.WriteLine(res.NivelPrioridad);
            Console.ResetColor();

            Console.WriteLine($"  Técnica Aplicada : {res.TecnicaUsada}");
            Console.WriteLine($"  Modelo Ejecutado : {res.ModeloUtilizado}");
            Console.WriteLine($"  Tiempo de Proceso: {res.TiempoProcesamientoSegundos} segundos");
            Console.WriteLine("  ──────────────────────────────────────────────────────────────────────");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  RESPUESTA EMITIDA POR EL MODELO:");
            Console.WriteLine(res.RespuestaRawIA);
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ══════════════════════════════════════════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine("\n  Presione cualquier tecla para retornar al menú...");
            Console.ReadKey();
        }
    }
}

