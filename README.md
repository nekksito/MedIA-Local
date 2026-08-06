# MedIA-Local: Sistema Inteligente de Triaje Médico Preliminar y Asistencia Clínica con IA Local

**Estudiante**: Sebastián Alexander Luciano Aquino  
**Matrícula**: MT-2024-00100  
**Asignatura**: INF-4350 - Tecnologías de la Inteligencia Artificial  
**Docente**: Prof. Luis Javiel Fortuna Uribe  
**Institución**: Universidad Federico Henríquez y Carvajal (UFHEC) — Campus Metropolitano  
**Usuario GitHub**: @nekksito  
**Proyecto**: MedIA-Local: Sistema Inteligente de Triaje Médico Preliminar con Ollama y C#  

---

## Estructura del Proyecto

```
MedIA-Local/
├── Documento/
│   ├── Documento_Propuesta_IA_Local_UFHEC.pdf   # Informe técnico en formato PDF
│   └── generar_pdf.py                           # Script de generación del PDF
├── PrototipoCsharp/
│   ├── Program.cs                               # Prototipo principal en C# (.NET 8.0)
│   ├── Services/                                # Cliente Ollama REST + Prompt Engineering
│   ├── Models/                                  # DTOs y modelos de datos
│   ├── Data/                                    # Expedientes clínicos de prueba (.txt)
│   ├── MedIALocal.csproj                        # Proyecto de C#
│   ├── README.md                                # Documentación técnica del prototipo
│   └── .gitignore                               # Configuración de exclusiones de Git
└── README.md                                    # Documento maestro del repositorio
```

---

## Resumen del Sistema

### 1. Documento Conceptual Técnico (PDF)
* **Ubicación**: Documento/Documento_Propuesta_IA_Local_UFHEC.pdf
* **Formato**: Redacción formal siguiendo los lineamientos académicos de la institución.
* **Contenido**: Análisis del problema de saturación hospitalaria, propuesta de arquitectura local privada, beneficios operativos, análisis de riesgos y marco ético.

---

### 2. Prototipo Funcional en C# (.NET 8.0)
* **Ubicación**: PrototipoCsharp/
* **Características**:
  - Conexión REST a API local de Ollama (http://localhost:11434/api/generate).
  - **Módulo Fallback de Reglas Locales**: Garantiza operatividad sin depender del servidor activo.
  - **4 Técnicas de Prompt Engineering**:
    1. Role / System Prompting
    2. Few-Shot Prompting
    3. Chain-of-Thought (CoT)
    4. Structured Output (JSON)
  - Carga y procesamiento de expedientes clínicos en formato texto (.txt).
  - Exportación de historiales de triaje en formato JSON.

---

## Instrucciones de Compilación y Ejecución

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/nekksito/MedIA-Local.git
   cd MedIA-Local/PrototipoCsharp
   ```

2. Compilar el proyecto:
   ```bash
   dotnet build
   ```

3. Ejecutar la aplicación:
   ```bash
   dotnet run
   ```

