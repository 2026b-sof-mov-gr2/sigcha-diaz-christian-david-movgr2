# PoliPréstamos

Aplicación móvil desarrollada en **.NET MAUI** para digitalizar y agilizar el control de préstamos de equipos de laboratorio y casilleros en la **Escuela Politécnica Nacional (EPN)**, reemplazando el registro manual en papel por una interfaz nativa con persistencia local en **SQLite**.

---

## Objetivo

Brindar una herramienta móvil rápida y ordenada para registrar entregas, verificar garantías estudiantiles (retención de carné) y controlar fechas de devolución, demostrando la arquitectura de renderizado nativo de .NET MAUI mediante **Handlers** e interoperabilidad directa con APIs de Android.

---

## Flujo de la Aplicación (5 Pantallas)

1. **Carga (`CargaPage`):** Pantalla de arranque institucional con logotipo vectorial (`Path`) e indicador de progreso (`ActivityIndicator`).
2. **Inicio de Sesión (`LoginPage`):** Autenticación con campos estilo Material Design 3 (`Entry` con soporte de contraseña oculta y alternancia de visibilidad).
3. **Listado de Préstamos (`MainPage` — Read):**
   * Lista reciclable de alto rendimiento (`CollectionView`) con tarjetas personalizables e íconos vectoriales por categoría.
   * Búsqueda en tiempo real por artículo o estudiante.
   * Botón flotante (`+`) para nuevos registros y barra de navegación inferior (*Préstamos*, *Usuario*, *Ajustes*).
4. **Formulario de Solicitud (`FormularioPage` — Create / Update):**
   * Creación y edición de préstamos al tocar una tarjeta existente.
   * Selector táctil de categoría, calendario visual mensual sincronizado con el `DatePicker` nativo y control `Switch` para *Carné en garantía*.
5. **Confirmación de Devolución (`MainPage` — Delete):**
   * Diálogo modal nativo (`DisplayAlert` → `AlertDialog`) para confirmar la entrega.
   * Notificación nativa no intrusiva (`android.widget.Toast`) al completar la acción.

---

## Arquitectura y Mapeo Nativo (Handlers)

A diferencia de frameworks que dibujan su propia interfaz sobre un lienzo, **.NET MAUI** traduce cada control XAML a su vista nativa real mediante **Handlers**, generando un árbol de vistas 100% nativo inspeccionable en el *Layout Inspector* de Android Studio:

| Pantalla / Elemento | Control en .NET MAUI (XAML / C#) | Vista Nativa en Android (Handler) |
| :--- | :--- | :--- |
| **Indicador de carga** | `ActivityIndicator` | `android.widget.ProgressBar` |
| **Campos de texto y clave** | `Entry` (`IsPassword`) | `androidx.appcompat.widget.AppCompatEditText` |
| **Botones de acción** | `Button` | `com.google.android.material.button.MaterialButton` |
| **Lista de préstamos** | `CollectionView` | `MauiRecyclerView` (`RecyclerView`) |
| **Tarjetas e íconos** | `Border` + `Path` | `ContentViewGroup` + `ShapeView` |
| **Selector de fecha** | `DatePicker` | `android.app.DatePickerDialog` |
| **Garantía de carné** | `Switch` | `androidx.appcompat.widget.SwitchCompat` |
| **Confirmación de borrado** | `DisplayAlert` | `androidx.appcompat.app.AlertDialog` |
| **Notificación del sistema** | Bloque `#if ANDROID` | `android.widget.Toast` |

### Interoperabilidad Nativa (`Toast`)

Para mostrar mensajes breves de confirmación sin depender de plugins de terceros, el servicio `NativeFeedbackService` utiliza directivas de compilación condicional (`#if ANDROID`) para acceder al contexto de la actividad actual e invocar el SDK de Android directamente desde C#:

```csharp
#if ANDROID
var context = Platform.CurrentActivity ?? Android.App.Application.Context;
Android.Widget.Toast.MakeText(
    context,
    mensaje,
    Android.Widget.ToastLength.Short
)?.Show();
#endif
```

---

## Persistencia Local (SQLite)

El almacenamiento de los registros se gestiona de forma asíncrona mediante **`sqlite-net-pcl`** en el archivo `poliprestamos.db3` dentro de `FileSystem.AppDataDirectory`. En la primera ejecución, el servicio `SqlitePrestamoService` precarga datos de demostración que pueden restablecerse en cualquier momento desde la pestaña **Ajustes**.

---

## Estructura del Proyecto

```text
PoliPrestamos/
├── Models/
│   └── Prestamo.cs                  # Entidad SQLite y geometrías vectoriales (PathGeometry)
├── Services/
│   ├── SqlitePrestamoService.cs     # Operaciones CRUD asíncronas sobre SQLite
│   └── NativeFeedbackService.cs     # Interoperabilidad nativa (#if ANDROID) para Toast
├── Views/
│   ├── CargaPage.xaml(.cs)          # Splash screen con logotipo vectorial
│   ├── LoginPage.xaml(.cs)          # Pantalla de acceso institucional
│   └── FormularioPage.xaml(.cs)     # Formulario Create / Update con calendario y Switch
├── MainPage.xaml(.cs)               # Listado Read, búsqueda, navegación inferior y flujo Delete
└── App.xaml.cs                      # Configuración de ventana y tema claro
```

---

## Requisitos e Instalación

### Prerrequisitos
* **Visual Studio 2022** (v17.8 o superior) con la carga de trabajo **Desarrollo de la interfaz de usuario de aplicaciones multiplataforma (.NET MAUI)**.
* **.NET SDK 8.0** o **.NET SDK 9.0**.
* **Android SDK** (API 34 o superior) y un emulador configurado (o dispositivo físico con Depuración USB habilitada).

### Paquetes NuGet utilizados
* `sqlite-net-pcl`
* `SQLitePCLRaw.bundle_green`

### Ejecución
1. Clona el repositorio:
   ```bash
   git clone https://github.com/CrisDavidSD/PoliPrestamos.git
   cd PoliPrestamos
   ```
2. Abre `PoliPrestamos.sln` en Visual Studio 2022.
3. Restaura los paquetes NuGet (`dotnet restore`).
4. En la barra superior de destino, selecciona tu **Android Emulator** (o dispositivo Android local) y presiona **`F5`** para compilar y ejecutar.

---

## Autor

**Christian David Sigcha Díaz**  
Ingeniería en Software — Escuela Politécnica Nacional