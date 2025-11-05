# VR-CUIDA# 🥽 VR-CUIDA - Virtual Reality Healthcare Training System# Análisis del Proyecto VR-CUIDA



Sistema de menú de salida para aplicaciones VR en Meta Quest.



## Descripción[![Unity Version](https://img.shields.io/badge/Unity-6000.2.6f2-black.svg?style=flat&logo=unity)](https://unity.com/)Este documento detalla la configuración del proyecto de Unity para Meta Quest y la arquitectura de la escena del menú principal.



Proyecto de realidad virtual desarrollado en Unity que implementa un menú interactivo en la muñeca para salir de la aplicación. El menú aparece al mantener presionado un botón y permite confirmar la salida de forma intuitiva.[![Platform](https://img.shields.io/badge/Platform-Meta%20Quest%202%2F3-blue.svg?style=flat)](https://www.meta.com/quest/)



## Características[![OpenXR](https://img.shields.io/badge/XR-OpenXR%201.15.1-green.svg?style=flat)](https://www.khronos.org/openxr/)## 1. Configuración del Proyecto para Meta Quest



- Menú en la muñeca activado por botón[![URP](https://img.shields.io/badge/Render-URP%2017.2.0-orange.svg?style=flat)]()

- Diálogo de confirmación antes de salir

- Interacción con raycast XREl proyecto está configurado para funcionar en dispositivos Meta Quest utilizando las herramientas estándar y recomendadas por Unity.

- Optimizado para Meta Quest 2/3

> Sistema de entrenamiento en Realidad Virtual para el sector salud, desarrollado con Unity 6 para dispositivos Meta Quest.

## Requisitos

### Información del Editor

- Unity 6000.2.6f2 o superior

- XR Interaction Toolkit 3.2.1## 📋 Tabla de Contenidos

- OpenXR 1.15.1

- Meta Quest 2 o 3-   **Versión de Unity**: Unity 6000.2.6f2 (Unity 6)



## Instalación- [Características](#-características)-   **Plataforma de Destino**: Android (Meta Quest)



1. Clonar el repositorio- [Requisitos](#-requisitos)-   **Sistema XR**: OpenXR

2. Abrir el proyecto en Unity

3. Configurar el build para Android- [Instalación Rápida](#-instalación-rápida)

4. Compilar e instalar en el Quest

- [Estructura del Proyecto](#-estructura-del-proyecto)### Configuración Principal de XR

## Uso

- [Componentes Principales](#-componentes-principales)

En la escena `ExitScene` está todo configurado. El menú aparece al mantener presionado el botón B (mano derecha) durante 1 segundo.

- [Testing en Meta Quest](#-testing-en-meta-quest)-   **Framework**: Se utiliza **OpenXR** como el plugin de XR, que es el estándar actual para desarrollar aplicaciones de realidad virtual en Unity.

## Estructura del Proyecto

- [Documentación](#-documentación)-   **Loaders Activos**: 

```

Assets/- [Tecnologías](#️-tecnologías)    - Android: OpenXR Loader

├── Scenes/

│   └── ExitScene.unity- [Contribuir](#-contribuir)    - Standalone: OpenXR Loader (para pruebas en PC)

├── VR-CUIDA/

│   ├── Scripts/-   **Compatibilidad con Meta Quest**: La integración específica se logra a través del **Meta Quest Support Feature** (`com.unity.openxr.feature.metaquest`), que está **habilitado** en la configuración de OpenXR para Android.

│   │   ├── Managers/

│   │   │   └── AppManagerVR.cs## ✨ Características    -   **Archivo de Configuración Principal**: `Assets/XR/Settings/OpenXRPackageSettings.asset`

│   │   └── UI/

│   │       └── WristMenu/    -   **Configuración General**: `Assets/XR/XRGeneralSettingsPerBuildTarget.asset`

│   ├── Prefabs/

│   │   └── UI/### 🖐️ Sistema de Menú de Muñeca (Wrist Menu)    -   **Dispositivos de Destino Configurados**: 

│   └── Materials/

│       └── UI/El sistema principal de UI en VR implementado como menú flotante en la muñeca:        - Quest (habilitado)

```

        - Quest 2 (habilitado)

## Licencia

- ✅ **Activación intuitiva**: Mantener botón presionado por 1 segundo        - Quest Pro (habilitado)

MIT License - ver archivo LICENSE para más detalles.

- ✅ **Posicionamiento dinámico**: Se ajusta automáticamente a la muñeca izquierda        - Quest 3 (habilitado)

## Contacto

- ✅ **Animaciones fluidas**: Transiciones suaves de escala (0 → 1)        - Quest 3S (habilitado)

Fabián Toledo - Universidad Católica del Norte

- ✅ **Feedback multimodal**: Audio espacial + feedback háptico    -   **Optimizaciones Activas**:

- ✅ **Diálogo de confirmación**: Previene salidas accidentales        - `optimizeBufferDiscards`: Activado

- ✅ **Interacción con ray casting**: Compatible con controladores Quest        - `symmetricProjection`: Desactivado

        - Render Mode: Multi-pass

### 🎯 Características Técnicas

### Configuración Adicional de Oculus

- 🎮 Sistema de interacción VR completo (XR Interaction Toolkit)

- 🖐️ Soporte de hand tracking (XR Hands)Además de OpenXR, el proyecto tiene configuraciones de Oculus en `Assets/XR/Settings/OculusSettings.asset`:

- 🎨 Renderizado optimizado para Quest (URP)-   **Stereo Rendering Mode (Android)**: Multi-view

- ⌨️ Input System moderno y extensible-   **Target Quest 3**: Habilitado

- 📝 UI con TextMesh Pro-   **Optimize Buffer Discards**: Activado

- 🔊 Audio espacial 3D-   **Phase Sync**: Activado

- 📦 Arquitectura modular y escalable-   **Shared Depth Buffer**: Activado



## 💻 Requisitos### Sistema de Input



### Para Desarrollo-   **Paquete Utilizado**: El proyecto usa el paquete **Input System** de Unity para gestionar todas las entradas de los mandos VR.

-   **Asset de Acciones**: Las asignaciones de botones, gatillos y joysticks se definen en `Assets/InputSystem_Actions.inputactions`.

| Componente | Versión Requerida |-   **Acceso Global**: Las acciones están configuradas como "Project-Wide Actions".

|------------|-------------------|-   **Perfiles de Controladores Habilitados en OpenXR**:

| Unity | 6000.2.6f2 (Unity 6 LTS) |    - **Meta Quest Touch Plus Controller Profile** (Android): **ACTIVADO** - Soporte para los controles más recientes de Meta Quest

| IDE | Visual Studio 2022 o Rider 2024+ |    - **Hand Interaction Profile** (Android y Standalone): **ACTIVADO** - Permite interacción con las manos

| Android SDK | API Level 29+ |    - **Hand Interaction Poses** (Android y Standalone): **ACTIVADO** - Reconocimiento de poses de manos

| JDK | 11 o superior |    - **Palm Pose** (Android): **ACTIVADO** - Seguimiento de la palma de la mano

| RAM | 8 GB mínimo (16 GB recomendado) |

| Espacio en disco | 10 GB |### Render Pipeline



### Para Deployment-   **Pipeline**: Se utiliza el **Universal Render Pipeline (URP)**. Esta es la opción recomendada para obtener un buen equilibrio entre calidad visual y rendimiento en plataformas móviles como Meta Quest.

-   **Validación**: El proyecto incluye validadores que comprueban la configuración de URP antes de compilar para evitar problemas de rendimiento o visuales.

- **Meta Quest 2** o **Meta Quest 3**

- **Cable USB-C** (para desarrollo)---

- **Developer Mode** activado en el Quest

- **ADB** (Android Debug Bridge) instalado## 2. Estructura del Proyecto



## 🚀 Instalación Rápida### Escenas del Proyecto



### 1. Clonar el RepositorioEl proyecto contiene las siguientes escenas en `Assets/Scenes/`:



```bash1.  **`MainMenu.unity`** (Build Index: 1) - **HABILITADA** en Build Settings

git clone https://github.com/[tu-usuario]/VR-CUIDA.git    -   Escena principal del menú con interfaz de usuario (2D tradicional)

cd VR-CUIDA2.  **`SampleScene.unity`** (Build Index: 0) - **DESHABILITADA** en Build Settings

```    -   Escena de ejemplo/prueba de Unity

3.  **`ExitButton.unity`** - No incluida en Build Settings

### 2. Abrir en Unity    -   Escena para pruebas del botón de salida

4.  **`ExitScene.unity`** - **NUEVA** - Escena preparada para VR ✅

1. Abre **Unity Hub**    -   Escena base con configuración completa de VR

2. Click en **Add** → **Add project from disk**    -   Incluye XR Origin con cámara y controladores

3. Selecciona la carpeta `VR-CUIDA/`    -   Contiene elementos básicos: suelo, iluminación y objetos de prueba

4. Unity descargará automáticamente los paquetes necesarios (puede tomar 5-10 min)

### Scripts Principales

### 3. Verificar Configuración

El proyecto tiene un script principal de menú ubicado en:

```bash-   **`Assets/Scripts/MainMenu.cs`**: Controla la lógica del menú principal

# Ejecutar script de validación (PowerShell)

.\validate-quest-build.ps1---

```

## 3. Análisis de la Escena `MainMenu`

### 4. Build para Quest

La escena `MainMenu` **NO utiliza XR Interaction Toolkit** como se esperaría en un proyecto VR típico. En su lugar, está diseñada como un **menú 2D tradicional** con Canvas en modo Screen Space.

1. `File` → `Build Settings`

2. Verifica `Platform: Android`### Estructura Actual de la Escena

3. Conecta tu Quest por USB

4. Click en `Build and Run`La jerarquía de la escena `MainMenu` es la siguiente:



¡Listo! La aplicación se instalará automáticamente en tu Quest.1.  **Main Camera** - Cámara estándar (no XR Origin)

    -   Position: (0, 1, -10)

## 📁 Estructura del Proyecto    -   Tagged como: MainCamera



```2.  **Directional Light** - Iluminación básica de la escena

VR-CUIDA/

├── Assets/3.  **Canvas** (Screen Space) - El menú principal

│   ├── Scenes/    -   **Componentes**:

│   │   ├── MainMenu.unity          # Menú principal 2D        - `Canvas` (modo Screen Space)

│   │   └── ExitScene.unity         # Escena de prueba VR (limpia y optimizada)        - `CanvasScaler`

│   ├── VR-CUIDA/        - `GraphicRaycaster`

│   │   ├── Prefabs/        - **`MainMenu.cs`** (Script del menú adjunto al Canvas)

│   │   │   └── UI/    

│   │   │       ├── WristMenu.prefab           # Prefab del menú de muñeca    -   **Estructura del Canvas**:

│   │   │       └── ConfirmQuitDialog.prefab   # Diálogo de confirmación        - `RawImage` - Imagen de fondo

│   │   └── Scripts/        - `Text (TMP)` - Título del menú

│   │       ├── Managers/        - **`Main Menu`** (Panel activo) - Contiene 3 botones:

│   │       │   └── AppManagerVR.cs            # Gestor principal de la app VR            - Button - Primer botón

│   │       ├── UI/            - Button (1) - Segundo botón

│   │       │   └── WristMenu/            - Button (2) - Tercer botón

│   │       │       ├── WristMenuController.cs       # Controlador del menú        - **`PlataformaPSDF`** (Panel inactivo) - Menú secundario con 3 botones

│   │       │       ├── WristMenuButton.cs           # Botones interactivos        - **`PlataformaCP`** (Panel inactivo) - Menú secundario con 3 botones

│   │       │       └── ConfirmQuitDialog.cs         # Diálogo de salida

│   │       └── Editor/4.  **EventSystem** - Sistema de eventos de Unity UI

│   │           └── WristMenuSetupTool.cs      # Herramienta de configuración    -   **Componentes**:

│   ├── InputSystem_Actions.inputactions       # Configuración de controles        - `EventSystem`

│   └── XR/                                    # Configuraciones OpenXR        - **`InputSystemUIInputModule`** - Módulo de UI del nuevo Input System

├── Documentation/

│   ├── Guides/### Lógica del Script `MainMenu.cs`

│   │   └── QUEST_TESTING_SETUP.md   # Guía completa de testing en Quest

│   └── Development/El script `MainMenu.cs` es simple y directo:

│       └── EXITSCENE_PREPARATION_SUMMARY.md

├── ProjectSettings/                 # Configuraciones del proyecto### Lógica del Script `MainMenu.cs`

├── .gitignore                       # Archivos ignorados por Git

├── README.md                        # Este archivoEl script `MainMenu.cs` es simple y directo:

├── TECHNICAL_ANALYSIS.md            # Análisis técnico detallado

└── validate-quest-build.ps1         # Script de validación automática```csharp

```public class MainMenu : MonoBehaviour

{

## 🎮 Componentes Principales    public GameObject PlataformaPSDF;

    public GameObject PlataformaCP;

### AppManagerVR    public GameObject mainMenu;

**Singleton** que gestiona el ciclo de vida de la aplicación VR.

    public void openPlataformaPSDF()

```csharp    {

// Características principales:        mainMenu.SetActive(false);

- Inicialización automática en Awake()        PlataformaPSDF.SetActive(true);

- Detección de hold button (1 segundo) para abrir menú    }

- Gestión de referencias al menú de muñeca

- Modo debug configurable    public void openPlataformaCP()

- DontDestroyOnLoad para persistencia entre escenas    {

```        mainMenu.SetActive(false);

        PlataformaCP.SetActive(true);

### WristMenuController    }

Controla el posicionamiento y animaciones del menú de muñeca.

    public void openMainMenu()

```csharp    {

// Funcionalidades:        mainMenu.SetActive(true);

- Posicionamiento relativo a la mano (8cm arriba, 5cm adelante)        PlataformaPSDF.SetActive(false);

- Rotación hacia la cámara para fácil visualización        PlataformaCP.SetActive(false);

- Animaciones suaves (ease out cubic para show, linear para hide)    }

- Reproducción de audio espacial

- Update continuo de posición en cada frame    public void QuitGame()

```    {

        Application.Quit();

### WristMenuButton    }

Botones interactivos compatibles con XR Interaction Toolkit.}

```

```csharp

// Características:**Funcionalidades**:

- Hover effects (scale 1.15x)-   `openPlataformaPSDF()`: Abre el menú de Plataforma PSDF y oculta el menú principal

- Click handling con SelectEnterEventArgs-   `openPlataformaCP()`: Abre el menú de Plataforma CP y oculta el menú principal

- Tres tipos de acciones: Resume, Settings, Quit-   `openMainMenu()`: Vuelve al menú principal ocultando los otros paneles

- Feedback háptico en interacciones-   `QuitGame()`: Sale de la aplicación

- Sonidos de hover y click

```### Flujo de Interacción del Usuario



### ConfirmQuitDialog**⚠️ IMPORTANTE**: Dado que la escena actual **NO tiene XR Origin ni controladores VR**, el menú funciona como un menú 2D tradicional:

Diálogo de confirmación para prevenir salidas accidentales.

### Flujo de Interacción del Usuario

```csharp

// Funcionalidad:**⚠️ IMPORTANTE**: Dado que la escena actual **NO tiene XR Origin ni controladores VR**, el menú funciona como un menú 2D tradicional:

- Dos botones: Yes (confirma) / No (cancela)

- Application.Quit() en confirmación1.  En el **Editor de Unity**: El usuario hace clic con el mouse en los botones.

- Cierra y vuelve al menú si se cancela2.  En **Meta Quest** (cuando se compile): Se necesitará añadir un sistema de interacción VR para que funcione correctamente. Actualmente el proyecto tiene el Input System configurado pero falta el XR Origin en la escena.

```

### ⚠️ Consideraciones Importantes para VR

## 🧪 Testing en Meta Quest

**El proyecto tiene configuración de VR pero la escena MainMenu NO está preparada para VR**. Para que funcione correctamente en Meta Quest, necesitarás:

### Preparación del Quest

1.  **Añadir un XR Origin** (o XR Rig) a la escena

1. **Activar Developer Mode:**2.  **Cambiar el Canvas** de Screen Space a **World Space**

   - Abre la app Meta Quest en tu smartphone3.  **Añadir XR Ray Interactors** en los controladores de las manos

   - Settings → Developer Mode → ON4.  **Configurar el EventSystem** para usar `XR UI Input Module` en lugar de `InputSystemUIInputModule`

5.  O alternativamente, usar el **Gaze Pointer** si quieres interacción con la mirada

2. **Conectar por USB:**

   - Conecta el Quest a tu PC con cable USB-C---

   - Pon el headset y acepta "Allow USB debugging"

## 4. Escena ExitScene - Plantilla VR Base ✅

3. **Verificar conexión:**

   ```bashLa escena `ExitScene` es una **escena completamente preparada y profesional para VR** que sirve como plantilla base para desarrollar contenido VR. Ha sido analizada y optimizada para asegurar el máximo rendimiento y compatibilidad con Meta Quest.

   adb devices

   # Debe mostrar tu Quest listado### Componentes Verificados y Optimizados

   ```

✅ **XR Origin** - Configurado profesionalmente con:

### Build and Deploy-   `Unity.XR.CoreUtils.XROrigin` - Sistema de seguimiento XR

-   `XRInputModalityManager` - Gestión de modalidades de entrada (manos/controladores)

#### Método 1: Build and Run (Recomendado)-   Camera Y Offset: 1.1176m (altura estándar de piso a ojos)

```

1. Unity → File → Build Settings✅ **Main Camera** - Totalmente preparada:

2. Platform: Android (debe estar activo)-   `Camera` component - Configurado para VR

3. Conecta Quest por USB-   `TrackedPoseDriver` - Seguimiento de posición/rotación de la cabeza

4. Click "Build and Run"-   `AudioListener` - Para audio espacial 3D

5. Selecciona ubicación del APK-   Tag: MainCamera (requerido por Unity)

6. Unity compila e instala automáticamente-   Posición: 1.6m de altura (altura realista de ojos)

```

✅ **Controladores Izquierdo y Derecho** - Completamente funcionales:

#### Método 2: Build + Manual Install-   `XRRayInteractor` - Permite apuntar e interactuar con objetos

```bash    - Configurado para UI interaction

# 1. Build desde Unity (guarda como VR-CUIDA.apk)    - Raycast distance: 30m

    - Sphere cast radius: 0.1m

# 2. Instalar con ADB-   `ActionBasedController` - Input handling basado en acciones

adb install VR-CUIDA.apk    - Listo para recibir acciones del Input System

    - Soporta vibración háptica

# Si ya está instalado, reinstalar:    - Tracking de posición/rotación

adb install -r VR-CUIDA.apk

```✅ **Directional Light** - Iluminación profesional:

-   Componente Light configurado

#### Método 3: SideQuest (User-Friendly)-   Universal Render Pipeline Additional Light Data

```-   Rotación optimizada (50°, -30°, 0°) para buena distribución de luz

1. Descarga SideQuest: https://sidequestvr.com/

2. Conecta Quest✅ **EventSystem** - Sistema de eventos preparado:

3. Click "Install APK file from folder"-   `EventSystem` component

4. Selecciona tu APK-   `InputSystemUIInputModule` - Compatible con el nuevo Input System

5. La app aparecerá en "Unknown Sources"

```### Estructura de la Escena ExitScene



### Secuencia de Testing del Wrist Menu#### Elementos Principales:



1. **Abrir Menú:**1.  **XR Origin** (Posición: 0, 0, 0)

   - Mantén presionado el botón configurado (Grip/Trigger izquierdo)    -   El sistema de seguimiento XR del jugador

   - Mantener por 1 segundo completo    -   **Camera Offset** - Contenedor para la cámara y controladores

   - El menú debe aparecer en tu muñeca izquierda con animación        -   **Main Camera** (Posición: 0, 1.6, 0) - Cámara VR a altura de ojos (1.6m)

            - Tag: MainCamera

2. **Interactuar con Botones:**            - Componente Camera configurado

   - Apunta con el ray del controlador derecho        -   **LeftHand Controller** (Posición: -0.5, 1, 0.5) - Controlador izquierdo

   - Observa el hover effect (scale up)        -   **RightHand Controller** (Posición: 0.5, 1, 0.5) - Controlador derecho

   - Click en "Resume" → menú se cierra

   - Click en "Quit" → aparece diálogo de confirmación2.  **Ground** (Posición: 0, 0, 0)

    -   Plano escalado (20x20 unidades)

3. **Confirmar Salida:**    -   Escala: 2, 1, 2

   - Click en "Yes" → App se cierra (vuelve a Quest Home)    -   Sirve como suelo de la escena

   - Click en "No" → Vuelve al menú principal

3.  **Directional Light** (Posición: 0, 3, 0)

Para una guía completa de testing, ver: [`Documentation/Guides/QUEST_TESTING_SETUP.md`](Documentation/Guides/QUEST_TESTING_SETUP.md)    -   Rotación: 50°, -30°, 0°

    -   Iluminación direccional principal

## 📚 Documentación

4.  **EventSystem**

- **[QUEST_TESTING_SETUP.md](Documentation/Guides/QUEST_TESTING_SETUP.md)** - Guía completa de testing en Quest (450+ líneas)    -   EventSystem para UI

  - Verificación de componentes    -   InputSystemUIInputModule para el nuevo Input System

  - Configuración de Build Settings

  - Deployment methods (3 opciones)5.  **Objetos de Ejemplo**:

  - Secuencia de testing (5 tests)    -   **Wall_Example** (Posición: 0, 1, 3) - Muro de referencia

  - Troubleshooting detallado        - Escala: 4, 2, 0.1 (ancho, alto, grosor)

  - Performance targets    -   **TestCube_1** (Posición: 1, 0.5, 2) - Cubo de prueba derecho

    -   **TestCube_2** (Posición: -1, 0.5, 2) - Cubo de prueba izquierdo

- **[EXITSCENE_PREPARATION_SUMMARY.md](Documentation/Development/EXITSCENE_PREPARATION_SUMMARY.md)** - Resumen de preparación de escena    -   **TestSphere** (Posición: 0, 0.5, 1.5) - Esfera de prueba central

  - Componentes verificados

  - Errores corregidos### Características Profesionales de ExitScene

  - Métricas de desarrollo

✅ **Totalmente preparada para VR**:

- **[TECHNICAL_ANALYSIS.md](TECHNICAL_ANALYSIS.md)** - Análisis técnico completo del proyecto-   XR Origin con todos los componentes necesarios

  - Configuración XR detallada-   Cámara con TrackedPoseDriver para seguimiento de cabeza

  - Arquitectura de escenas-   Controladores con XRRayInteractor para interacción

  - Sistema de Input-   AudioListener para audio espacial

  - Render Pipeline-   EventSystem configurado para UI VR



## 🛠️ Tecnologías✅ **Optimizada para Meta Quest**:

-   Utiliza Universal Render Pipeline (URP)

### Core Unity Packages-   Geometría simple para buen rendimiento

-   Componentes estándar de XR Interaction Toolkit

| Package | Versión | Propósito |-   Compatible con OpenXR

|---------|---------|-----------|

| **XR Interaction Toolkit** | 3.2.1 | Sistema de interacción VR (ray casting, grab, UI) |✅ **Lista para usar**:

| **XR Hands** | 1.5.0 | Hand tracking y pose detection |-   Iluminación configurada profesionalmente

| **OpenXR Plugin** | 1.15.1 | Runtime XR multiplataforma (Khronos estándar) |-   Suelo y geometría de referencia

| **Input System** | 1.14.2 | Sistema de input moderno basado en acciones |-   Sistema de interacción con rayos funcional

| **Universal Render Pipeline** | 17.2.0 | Pipeline de render optimizado para Quest |-   Sin errores ni warnings en consola

| **TextMesh Pro** | 3.0.6 | Renderizado avanzado de texto UI |

| **XR Core Utils** | 2.4.0 | Utilidades comunes para XR |✅ **Fácil de extender**:

-   Objetos de ejemplo para referencia de escala

### Configuración OpenXR-   Estructura limpia y organizada

-   Puedes añadir tu contenido directamente

- **Meta Quest Support Feature** ✅ Enabled-   Base sólida para cualquier experiencia VR

- **Hand Interaction Profile** ✅ Enabled

- **Meta Quest Touch Plus Controller Profile** ✅ Enabled### Análisis de Calidad Realizado

- **Interaction Profiles:**

  - Oculus Touch Controller Profile✅ **Sin errores críticos**: La escena no tiene errores de compilación  

  - Hand Interaction Profile✅ **Componentes correctos**: Todos los componentes XR están bien configurados  

  - Palm Pose✅ **Referencias válidas**: No hay referencias faltantes o rotas  

✅ **Buenas prácticas**: Sigue las convenciones de Unity para VR  

### Build Settings✅ **Rendimiento**: Optimizada con geometría simple y pocos objetos



- **Platform:** Android### Cómo Usar ExitScene

- **Scripting Backend:** IL2CPP

- **Target Architectures:** ARM641.  **Para empezar un nuevo nivel/experiencia**:

- **Minimum API Level:** Android 10.0 (API 29)    -   Duplica `ExitScene.unity` y renómbrala

- **Target API Level:** Android 12.0 (API 31)    -   Borra los objetos de ejemplo (TestCube_1, TestCube_2, TestSphere, Wall_Example)

- **Graphics API:** OpenGLES3, Vulkan    -   Añade tu contenido manteniendo el XR Origin, Ground y Directional Light



## 🤝 Contribuir2.  **Para probar en Unity**:

    -   Abre la escena en Unity

Este es un proyecto educativo/privado. Si encuentras bugs o tienes sugerencias:    -   Dale Play - verás la escena desde la perspectiva VR

    -   En el editor, puedes moverte con WASD y mouse

1. Abre un **Issue** describiendo el problema o mejora

2. Incluye:3.  **Para compilar a Meta Quest**:

   - Pasos para reproducir (si es bug)    -   Añade la escena a Build Settings (File > Build Settings)

   - Screenshots o videos    -   Asegúrate de que la plataforma sea Android

   - Logs de Unity Console    -   Compila y despliega en tu Quest

   - Modelo de Quest usado

---

## 📊 Performance Targets

## 5. Cómo Añadir Nuevas Funcionalidades

### Meta Quest 2

- **Frame Rate:** 72 FPS mínimo### Para Añadir un Nuevo Panel de Menú

- **Draw Calls:** < 200

- **Tris on Screen:** < 100K1.  **Crear un Nuevo Panel en el Canvas**: 

- **Texture Memory:** < 512 MB    -   En la jerarquía, duplica uno de los paneles existentes (`PlataformaPSDF` o `PlataformaCP`)

- **Total Memory:** < 2 GB    -   Renómbralo (por ejemplo, `NuevoPanelMenu`)

    -   Desactívalo por defecto (desmarcar el checkbox en Inspector)

### Meta Quest 3

- **Frame Rate:** 90 FPS objetivo, 72 FPS mínimo2.  **Añadir Referencia en `MainMenu.cs`**:

- **Draw Calls:** < 250    ```csharp

- **Tris on Screen:** < 150K    public GameObject NuevoPanelMenu;  // Añadir esta línea

- **Texture Memory:** < 768 MB    ```

- **Total Memory:** < 3 GB

3.  **Crear Función para Abrir el Panel**:

## 📝 Estado del Proyecto3.  **Crear Función para Abrir el Panel**:

    ```csharp

**Versión Actual:** 0.1.0 (Alpha)    public void openNuevoPanel()

    {

### Completado ✅        mainMenu.SetActive(false);

- [x] Sistema de Wrist Menu completo        PlataformaPSDF.SetActive(false);

- [x] Diálogo de confirmación de salida        PlataformaCP.SetActive(false);

- [x] Escena de prueba VR optimizada        NuevoPanelMenu.SetActive(true);

- [x] Integración con XR Interaction Toolkit    }

- [x] Documentación completa de testing    ```

- [x] Script de validación automática

- [x] Assembly definitions configuradas4.  **Conectar el Botón en el Inspector**:

    -   Selecciona el botón que abrirá el nuevo panel

### En Desarrollo 🔄    -   En el evento `On Click()`, arrastra el GameObject `Canvas` (que tiene el script `MainMenu`)

- [ ] Agregar ExitScene a Build Settings    -   Selecciona la función `MainMenu` -> `openNuevoPanel()`

- [ ] Sistema de Settings (botón en menú)

- [ ] Assets de audio (hover, click, show, hide)### Para Añadir una Función de Cargar Escena

- [ ] Materiales visuales para botones

```csharp

### Planificado 📅using UnityEngine.SceneManagement;  // Añadir al inicio del archivo

- [ ] Sistema de locomotion (teleport + continuous)

- [ ] Hand tracking interactionpublic void LoadScene(string sceneName)

- [ ] Grab interactables system{

- [ ] Tutorial inicial VR    SceneManager.LoadScene(sceneName);

- [ ] Sistema de guardado/carga}

```

## 🎓 Créditos

Luego conecta esta función a un botón desde el Inspector.

**Desarrollado por:** [Tu Nombre]  

**Institución:** [Tu Universidad/Organización]  ---

**Fecha:** Noviembre 2025

## 6. Próximos Pasos Recomendados

## 📄 Licencia

Para que el proyecto funcione correctamente en Meta Quest:

Este proyecto es privado y con fines educativos.

### Para MainMenu (Pendiente):

---

1.  ✅ **Configuración de XR**: Ya está correctamente configurada con OpenXR y Meta Quest Support

<div align="center">2.  ✅ **Input System**: Ya está instalado y configurado

3.  ❌ **Falta XR Origin en la Escena**: Necesitas añadir un prefab de XR Origin a la escena MainMenu

**Desarrollado con** ❤️ **y** ☕ **usando Unity 6**4.  ❌ **Convertir Canvas a World Space**: Para que sea interactuable en VR

5.  ❌ **Añadir XR Interactors**: Para la interacción con los controladores

[🐛 Reportar Bug](../../issues) · [✨ Solicitar Feature](../../issues) · [📖 Ver Docs](Documentation/)

### Para ExitScene (Completado):

</div>

1.  ✅ **XR Origin**: Configurado y funcionando
2.  ✅ **Iluminación y Geometría**: Escena básica lista
3.  ✅ **EventSystem**: Preparado para UI
4.  🔄 **Opcional - Añadir Interacción**: Agregar XR Ray Interactors a los controladores
5.  🔄 **Opcional - Botón de Salida Flotante**: Seguir la guía en `QUIT_BUTTON_GUIDE.md`

---

## 7. Referencias de Archivos Clave

-   **Configuración XR**: `Assets/XR/Settings/OpenXRPackageSettings.asset`
-   **Input Actions**: `Assets/InputSystem_Actions.inputactions`
-   **Script del Menú**: `Assets/Scripts/MainMenu.cs`
-   **Escenas**:
    -   `Assets/Scenes/MainMenu.unity` - Menú 2D (necesita adaptación para VR)
    -   `Assets/Scenes/ExitScene.unity` - **Escena VR base lista para usar** ✅
-   **Build Settings**: Solo `MainMenu.unity` está habilitada para compilar
