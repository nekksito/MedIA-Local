# MedIA-Local: Sistema de Triaje Médico con IA Local (Ollama & C#)

**Desarrollado por**: Sebastián Alexander Luciano Aquino  
**Matrícula**: MT-2024-00100  
**Asignatura**: INF-4350 - Tecnologías de la Inteligencia Artificial  
**Docente**: Prof. Luis Javier Fortuna Uribe  
**Institución**: Universidad Federico Henríquez y Carvajal (UFHEC) — Campus Metropolitano  
**Usuario GitHub**: `@nekksito`  
**Tecnologías**: C# (.NET 8.0), Ollama REST API, Prompt Engineering (Few-Shot, Chain-of-Thought, System Prompting, Structured JSON).

---

## 📌 Descripción del Proyecto

**MedIA-Local** es un prototipo funcional desarrollado en C# que permite realizar triaje médico de urgencias asistido por Inteligencia Artificial de forma **100% local y privada**. 

Al ejecutarse mediante **Ollama**, los datos clínicos sensibles del paciente nunca abandonan la red institucional del hospital, garantizando el cumplimiento estricto de normativas de privacidad como **HIPAA**.

---

## 🚀 Requisitos del Sistema

1. **.NET 8.0 SDK** (o superior).
2. **Ollama** (Opcional para inferencia directa con modelo real).
   - Descarga: [https://ollama.com](https://ollama.com)
   - Comando para descargar el modelo: `ollama run llama3`

> 💡 **Nota**: Si el servidor Ollama no está encendido al ejecutar la aplicación, el prototipo activará automáticamente el **Módulo de Reglas Locales**, permitiendo probar la interfaz, el flujo de triaje y las 4 técnicas de Prompt Engineering sin necesidad de GPU o servicios activos.

---

## 🛠️ Cómo Ejecutar el Prototipo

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

---

## 🧠 Técnicas de Prompt Engineering Implementadas

El sistema permite seleccionar y evaluar de forma comparativa 4 técnicas fundamentales:

1. **Role / System Prompting**: Asigna la personalidad de un Especialista en Urgencias de Medicina de Emergencia.
2. **Few-Shot Prompting**: Proporciona ejemplos contextuales estructurados (vignettes clínicas) para guiar la respuesta de la IA.
3. **Chain-of-Thought (CoT)**: Obliga al modelo a realizar un análisis en cadena (Signos Vitales → Banderas Rojas → Sinergia con Antecedentes → Triaje Final).
4. **Structured JSON Output**: Extrae la evaluación clínica en formato JSON estándar para integración con registros médicos electrónicos (EHR).

---

## 📁 Estructura del Código

```
PrototipoCsharp/
├── Models/
│   ├── OllamaApiModels.cs    # DTOs de solicitud/respuesta HTTP para Ollama
│   └── TriageModels.cs       # Definición de estructuras clínicas y resultados
├── Services/
│   ├── OllamaService.cs      # Cliente REST API (http://localhost:11434) y Fallback
│   └── PromptEngineers.cs    # Implementación de las 4 técnicas de Prompting
├── Data/
│   ├── paciente_ejemplo_1.txt # Caso de prueba (Dolor torácico / Rojo)
│   └── paciente_ejemplo_2.txt # Caso de prueba (Cefalea ambulatoria / Verde)
├── Program.cs                # Consola interactiva con interfaz ANSI
├── README.md                 # Documentación del prototipo
└── .gitignore                # Exclusiones de Git
```

---

## 📄 Licencia

Desarrollado por **Sebastián Alexander Luciano Aquino** para el Trabajo Final de INF-4350 en la Universidad UFHEC.
