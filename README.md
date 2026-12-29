# QuickLook.Plugin.CotaPdf

[Español](README.es.md)

A [QuickLook](https://github.com/QL-Win/QuickLook) plugin that previews PDF files with the
[Cota PDF](https://github.com/robexe7/cotapdf) engine, written in Rust and aimed at large drawings and plans.
64-bit Windows only. Tested with QuickLook 4.6.0.

![Preview of a three-page PDF](docs/captura.png)

## Install

Download `QuickLook.Plugin.CotaPdf.qlplugin` from
[Releases](https://github.com/elderbaez/QuickLook.Plugin.CotaPdf/releases), select it in Explorer, press Space, click
**Install** and restart QuickLook.

To remove it, quit QuickLook and delete the `QuickLook.Plugin.CotaPdf` folder from the `QuickLook.Plugin` folder in its
[data location](https://github.com/QL-Win/QuickLook/wiki/Differences-Between-Distributions#user-data-location).

## Controls

| | |
|---|---|
| Wheel | Zooms. With several pages, the button above the thumbnails chooses between **Zoom** and **Pages** (scrolling); Ctrl does the opposite and Shift moves sideways. The choice is remembered |
| Drag over text | Selects it (elsewhere it pans). Double click selects a word, triple click a line; Ctrl+A everything; Ctrl+C or the right button copies. Scanned pages have no text |
| Click a thumbnail | Goes to that page |
| Drag | Moves the page |
| Double click | Fits the whole page / the width |
| PgUp, PgDn, Home, End, +, -, 0 | When the window is active (after clicking on it) |

Password-protected PDFs ask for the password. If the engine cannot open a file, QuickLook's own PDF viewer is used.
It is a viewer only: there is no search. The interface is in English and Spanish.

## Build

Run `.\compilar.ps1`, with Rust and QuickLook installed. The C# part is built with the `csc.exe` that ships with Windows.

- `nativo/`: Rust DLL with a small C interface over the engine, pinned to a commit.
- `complemento/`: the QuickLook plugin.
- `pruebas/`: test bench.

## Licenses

The plugin is GPL-3.0 (`LICENSE`), like QuickLook, whose library it links to. The Cota PDF engine is MIT
(`LICENSE-CotaPDF.txt`); the other libraries in the native DLL are listed in `THIRD-PARTY.txt`.

This is not an official Cota PDF or QuickLook project.