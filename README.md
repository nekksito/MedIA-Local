# PROYECTO FINAL: IMPLEMENTACIÓN DE IA LOCAL (INF-4350)

**Estudiante**: Sebastián Alexander Luciano Aquino  
**Matrícula**: MT-2024-00100  
**Asignatura**: INF-4350 - Tecnologías de la Inteligencia Artificial  
**Docente**: Prof. Luis Javier Fortuna Uribe  
**Institución**: Universidad Federico Henríquez y Carvajal (UFHEC) — Campus Metropolitano  
**Usuario GitHub**: `@nekksito`  
**Proyecto**: MedIA-Local: Sistema Inteligente de Triaje Médico Preliminar y Asistencia Clínica con IA Local (Ollama & C#)  
**Directorio General de Entregables**: `f:\Proyecto Sebastian\Proyecto`

---

## 📁 Estructura General del Proyecto

Esta carpeta contiene la totalidad de las 3 partes solicitadas en las directrices de la actividad final:

```
f:\Proyecto Sebastian\Proyecto\
├── Documento\
│   ├── Documento_Propuesta_IA_Local_UFHEC.pdf   # 📄 PARTE 1: INFORME FINAL EN PDF (Formato Estricto UFHEC)
│   └── generar_pdf.py                           # Script de generación del PDF con ReportLab
├── PrototipoCsharp\
│   ├── Program.cs                               # 💻 PARTE 2: PROTOTIPO FUNCIONAL EN C# (.NET 8.0)
│   ├── Services/                                # Ollama HTTP REST Client + 4 Técnicas de Prompting
│   ├── Models/                                  # DTOs y modelos de triaje
│   ├── Data/                                    # Carga de expedientes de prueba (.txt / RAG)
│   ├── MedIALocal.csproj                        # Proyecto compilable de .NET 8
│   ├── README.md                                # Documentación específica del prototipo C#
│   └── .gitignore                               # Configuración de exclusión para GitHub
├── Presentacion\
│   ├── Guion_Presentacion_Video.md              # 📹 PARTE 3: GUION DETALLADO PARA GRABACIÓN DE VIDEO
│   └── Diapositivas_Presentacion.md             # Contenido estructurado para las diapositivas
└── README.md                                    # 📌 ESTE DOCUMENTO MAESTRO DE INSTRUCCIONES
```

---

## 📜 Resumen de las 3 Partes del Proyecto

### 📄 Parte 1: Documento Conceptual (PDF)
* **Archivo**: `Documento/Documento_Propuesta_IA_Local_UFHEC.pdf`
* **Sustentante**: Sebastián Alexander Luciano Aquino (MT-2024-00100)
* **Docente**: Prof. Luis Javier Fortuna Uribe (Campus Metropolitano)
* **Especificaciones Cumplidas**:
  - Fuente Arial / Helvetica (12pt cuerpo, 14pt negrita en títulos/subtítulos).
  - Interlineado 2.00 (Doble espacio estricto), Texto Justificado, Color Negro.
  - **Introducción**: Abarca **exactamente 1 página completa** (Página 4).
  - **Conclusión**: Abarca **exactamente 1 página completa** (Página 8).
  - Portada Creativa, Hoja de Presentación Oficial, Tabla de Contenido, Temas 1 y 2 completos.
  - Referencias Bibliográficas en Normas APA 7ma Edición (Página 9).

---

### 💻 Parte 2: Prototipo Funcional en C# (.NET 8.0)
* **Ubicación**: `PrototipoCsharp/`
* **Características Destacadas**:
  - Conexión directa a API REST de Ollama (`http://localhost:11434/api/generate`).
  - **Módulo de Reglas Locales (Fallback)**: Funciona inmediatamente con `dotnet run` incluso si el servidor Ollama no está activo.
  - **4 Técnicas de Prompt Engineering**:
    1. *Role / System Prompting*
    2. *Few-Shot Prompting*
    3. *Chain-of-Thought (CoT)*
    4. *Structured Output (JSON)*
  - Menú de consola con estética de colores ANSI y personalización con datos del estudiante.
  - Módulo de carga de documentos de texto de pacientes (`.txt`).
  - Generación y exportación de reportes de historial en JSON.
* **Instrucciones para Ejecutar**:
  ```bash
  cd PrototipoCsharp
  dotnet build
  dotnet run
  ```

---

### 📹 Parte 3: Presentación y Grabación
* **Ubicación**: `Presentacion/`
* **Contenido**:
  - `Guion_Presentacion_Video.md`: Guion minuto a minuto para grabar la explicación del video (5-7 minutos) personalizado para Sebastián.
  - `Diapositivas_Presentacion.md`: Esquema diapositiva por diapositiva listo para presentar.

---

## 🚀 Entregables Finales para la Plataforma UFHEC

Para realizar la entrega formal en la plataforma universitaria, el estudiante debe subir:

1. **El Documento PDF**: Subir el archivo `Documento/Documento_Propuesta_IA_Local_UFHEC.pdf`.
2. **El Enlace al Repositorio de GitHub**:
   - Subir la carpeta `PrototipoCsharp/` a tu cuenta de GitHub (`https://github.com/nekksito/MedIA-Local`).
3. **El Enlace al Video Grabado**:
   - Grabar la presentación siguiendo el `Guion_Presentacion_Video.md`.
   - Subir el video a Google Drive, OneDrive o YouTube (Modo Oculto/Unlisted).
   - Copiar el enlace de acceso público.
