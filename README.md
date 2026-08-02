<div align="center">
  <img src="logo.png" alt="ProcAnomalo Logo" width="200"/>
  <h1>ProcAnomalo</h1>
  <p><strong>Monitor de Procesos Inteligente con Detección de Anomalías basado en ML.NET</strong></p>
</div>

---

## 🤖 ¿Qué es ProcAnomalo?

**ProcAnomalo** es una herramienta avanzada de monitorización de procesos para Windows. A diferencia del Administrador de Tareas tradicional, ProcAnomalo no solo muestra las estadísticas de uso, sino que implementa **Inteligencia Artificial** de forma local para aprender el comportamiento normal de tu computadora y detectar anomalías en tiempo real. 

Si un proceso experimenta un comportamiento inusual (un pico de uso de CPU repentino, una posible fuga de memoria o una cantidad de hilos desproporcionada), la IA lo marcará automáticamente en **color rojo** para llamar tu atención.

## ✨ Características Principales

*   **Detección de Anomalías (Machine Learning):** Utiliza un modelo no supervisado de ML.NET (Algoritmo PCA) que entrena directamente con el historial de procesos de *tu* propia máquina, asegurando una detección personalizada.
*   **Monitorización en Tiempo Real:** Visualización en vivo de CPU, Memoria RAM (MB), Manejadores (Handles) y Subprocesos (Threads) de todos los procesos activos de Windows.
*   **Ajuste de Sensibilidad (Threshold):** Cuenta con un deslizador (TrackBar) que permite al usuario ajustar la sensibilidad del modelo en tiempo real. Ajusta a mayor rigidez para casos críticos o a menor sensibilidad para evitar falsos positivos.
*   **Recolección Silenciosa de Datos (Dataset Generator):** Funciona en segundo plano minimizado en la bandeja del sistema (System Tray). Captura instantáneas del estado del sistema en intervalos aleatorios (10-60 segundos) para nutrir de forma invisible el Dataset de entrenamiento y aprender cada vez más de la computadora.
*   **Instalación Limpia:** Instalador generado con Inno Setup que incluye todo lo necesario. Al publicarse de manera **Autocontenida** (*Self-Contained*), el usuario final no requiere instalar versiones de .NET adicionales.

---

## 🛠️ Tecnología Utilizada

*   **Lenguaje:** C# 14
*   **Framework:** .NET 10.0 (Windows)
*   **Interfaz Gráfica:** Windows Forms (WinForms)
*   **Inteligencia Artificial:** ML.NET (`Microsoft.ML`)
*   **Empaquetado y Distribución:** Inno Setup 6

---

## ⚙️ Datos Técnicos

### El Algoritmo (PCA)
ProcAnomalo implementa la detección de anomalías usando un algoritmo de **Análisis de Componentes Principales Aleatorizado (Randomized PCA)** para entrenamiento no supervisado, proporcionado por ML.NET.

1.  **Entrenamiento Inicial:** Al ejecutarse, extrae instantáneas locales y forma una línea base de "comportamiento normal".
2.  **Dataset Histórico (`procanomalo_dataset.csv`):** Los datos se almacenan constantemente en un CSV. Al hacer clic en "Reentrenar modelo", el sistema lee el histórico completo para perfeccionar el modelo.
3.  **Persistencia del Modelo (`model.zip`):** Para arranques instantáneos, el modelo entrenado se serializa a disco. ProcAnomalo carga el zip entrenado en lugar de reprocesar el CSV entero en cada inicio, garantizando rapidez extrema sin penalización de CPU al arrancar.

---

## 💻 Requerimientos del Sistema

*   **Sistema Operativo:** Windows 10 / Windows 11 (Arquitectura de 64-bits).
*   **Permisos:** Privilegios de administrador (requeridos únicamente por el instalador o si se desea monitorizar procesos del sistema restringidos).
*   **RAM Adicional:** Aprox. 50MB - 100MB (Debido a la naturaleza autocontenida de .NET 10 y ML.NET).

---

## 🚀 Uso e Instalación

1. Dirígete a la sección de **Releases** y descarga el archivo `ProcAnomalo_Setup_v1.0.0.exe`.
2. Ejecuta el instalador. Tendrás la opción de configurar que la aplicación inicie automáticamente con Windows de manera invisible (minimizada en tu bandeja del sistema) para no dejar de monitorear y aprender nunca.
3. El ícono se alojará junto al reloj del sistema. Puedes hacer doble clic para ver la interfaz o clic derecho para opciones como "Entrenar modelo ahora" o "Salir completamente".

---

## 📄 Licencia

Este proyecto está bajo la Licencia **MIT**. Consulta el archivo `License.txt` para más detalles.

> **Desarrollado por:** Jean Zamora
