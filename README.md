# Recorrido Virtual FEIRNNR - Versión Escritorio (PC)

Este repositorio contiene la adaptación para sistemas operativos Windows (Desktop) del recorrido interactivo de los laboratorios del Edificio 2 de la Facultad de la Energía, las Industrias y los Recursos Naturales No Renovables (FEIRNNR). 

Esta versión fue desarrollada para garantizar la accesibilidad del simulador a usuarios sin visores de Realidad Virtual, manteniendo la fidelidad visual, la inmersión arquitectónica a escala real y la interacción funcional con el entorno.

## 🛠️ Tecnologías y Versiones Utilizadas
* **Motor Gráfico:** Unity 6.0 (Versión 6000.0.59f2)
* **Pipeline Gráfico:** Universal Render Pipeline (URP)
* **Modelado y Topología Base:** Blender 4.4
* **Plataforma Destino:** Windows / PC Standalone

## 🎮 Controles de Usuario (New Input System)
* **W, A, S, D:** Movimiento del jugador.
* **Ratón (Mouse):** Control de la cámara.
* **Tecla 'E':** Interactuar con el entorno (abrir puertas, llamar ascensores).
* **Tecla 'ESC':** Salir de la aplicación.

## ⚙️ Requisitos del Sistema (Para Desarrollo)
* Unity Hub y Unity Editor `6000.0.59f2`.
* Módulo *Windows Build Support* instalado en el editor.
* Git LFS instalado localmente.

## 📥 Guía de Instalación y Clonado (Requisito Obligatorio)
Debido a la carga de modelos 3D y texturas, el proyecto requiere **Git LFS**. Ejecuta esto en tu consola:

1. `git lfs install`
2. `git clone https://github.com/Davud404/RecorridoLabs2-VersionEscritorio.git`
3. `cd [NOMBRE_DE_LA_CARPETA]`
4. `git lfs pull`

## ⚠️ Notas de Compilación (Build)
Para generar un nuevo archivo `.exe` desde Unity sin errores de librerías:
1. Ve a `Edit > Project Settings > XR Plug-in Management`.
2. Asegúrate de que la casilla **"Initialize XR on Startup"** esté **DESMARCADA** en la pestaña de PC (ícono del monitor).
3. Ve a `File > Build Settings`, selecciona Windows, y haz clic en **Build**.

## 🚀 Ejecución para Usuario Final
Si descargas una versión compilada:
1. Extrae la carpeta completa comprimida en tu equipo.
2. **Importante:** No separes los archivos. La carpeta `_Data` debe estar siempre en la misma ubicación que el ejecutable.
3. Abre `RecorridoLabs2.exe`.
