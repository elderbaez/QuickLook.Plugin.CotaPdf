# QuickLook.Plugin.CotaPdf

[English](README.md)

Complemento de [QuickLook](https://github.com/QL-Win/QuickLook) que muestra los PDF con el motor de
[Cota PDF](https://github.com/robexe7/cotapdf). Solo para Windows de 64 bits.

## Instalar

Descargar `QuickLook.Plugin.CotaPdf.qlplugin` de [Releases](https://github.com/elderbaez/QuickLook.Plugin.CotaPdf/releases), seleccionarlo en el Explorador, pulsar espacio, **Install** y reiniciar QuickLook. Para quitarlo: cerrar QuickLook y borrar `%APPDATA%\pooi.moe\QuickLook\QuickLook.Plugin\QuickLook.Plugin.CotaPdf`.

## Manejo

| | |
|---|---|
| Rueda | Amplía. Con varias hojas, el botón de encima de las miniaturas elige entre **Zoom** y **Hojas** (recorrerlas); Ctrl hace lo contrario de lo elegido y Mayús mueve a los lados. La elección se recuerda |
| Arrastrar sobre texto | Lo selecciona (fuera del texto mueve la hoja). Doble clic, la palabra; triple, la línea; Ctrl+A, todo; Ctrl+C o el botón derecho copian. Las hojas escaneadas no tienen texto |
| Clic en una miniatura | Va a esa hoja |
| Arrastrar | Mueve la hoja |
| Doble clic | Ajusta la hoja entera / al ancho |
| Re Pág, Av Pág, Inicio, Fin, +, -, 0 | Con la ventana activa (tras un clic en ella) |

## Cómo está hecho

- `nativo/`: DLL en Rust con una interfaz C mínima sobre el crate `motor`, fijado a un commit. Para actualizar el
  motor, cambiar `rev` en `Cargo.toml`.
- `complemento/`: C# 5 (lo compila el `csc.exe` de Windows). `Lienzo.cs` decide qué pintar y lo pide a un hilo aparte.
- Si el motor no puede abrir un fichero, se le pasa al visor de PDF que trae QuickLook.
- Los PDF de hasta 64 MB se leen a memoria para no bloquear el fichero mientras se ven.

Compilar: `.\compilar.ps1` (Rust y QuickLook instalados). Pruebas: `pruebas\Banco.cs`.

## Licencias

El complemento es GPL-3.0 (`LICENSE`), como QuickLook, con cuya biblioteca enlaza. El motor de Cota PDF es MIT
(`LICENSE-CotaPDF.txt`); las demás bibliotecas incluidas en la DLL nativa están en `THIRD-PARTY.txt`.

No es un proyecto oficial de Cota PDF ni de QuickLook.
