# Ruinas de Musgo

Prototipo jugable en 2D hecho en Unity a partir de mi escenario pixel art de ruinas cubiertas de musgo. Recorres las ruinas, recoges las gemas y entras en el portal del final.

## Cómo se juega
| Tecla | Acción |
|---|---|
| A / D o flechas | Moverse |
| Espacio | Saltar |
| Esc | Pausa (reanudar, reiniciar o volver al menú) |

- Empiezas con 3 vidas. Cada caída a un foso te quita una.
- Hay 8 gemas y cada una vale 100 puntos.
- Al llegar al portal azul se termina el nivel. Ahí se suman bonus por las vidas que te queden y por el tiempo.

## Qué incluye
- Menú principal con Jugar y Salir.
- Nivel con colisiones, movimiento, gemas y meta.
- Menú de pausa con Esc. El juego se congela mientras está abierto.
- HUD con vidas, gemas, puntuación y tiempo.
- Pantallas de nivel completado y de fin de partida.
- Música de fondo y 7 efectos de sonido: salto, gema, daño, victoria, fin de partida, clic y pausa.

## Abrir el proyecto
1. Unity **6000.6.3f1** (Unity 6).
2. Abre `Assets/Scenes/MainMenu.unity` y dale a Play.

Para volver a generar la build: menú **Ruinas > 2. Generar build de Windows**. Crea `Builds/Windows/RuinasDeMusgo_Windows.zip`.

## Organización
```
Assets/
  Art/            escenario pixel art (capas, spritesheet, .psd)
  Audio/Music     música de fondo
  Audio/SFX       efectos de sonido
  Fonts/          fuentes pixel y sus licencias
  Prefabs/        Gem.prefab
  Scenes/         MainMenu y Level01
  Scripts/        scripts del juego (Editor/ guarda el montador de escenas y la build)
  Sprites/UI      botones, paneles, corazones
  Sprites/Items   gemas
Docs/             listado de recursos externos y sus licencias
```

## Recursos y licencias
Están todos en [Docs/Recursos_Externos.md](Docs/Recursos_Externos.md). El arte, la música y los sonidos son míos. Las fuentes (Press Start 2P y Silkscreen) tienen licencia SIL Open Font License 1.1.
