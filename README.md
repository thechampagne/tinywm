# TinyWM

Forth port of [TinyWM](https://github.com/mackstann/tinywm).

## Quick Start

```sh
Xephyr -screen 800x600 :1 &
DISPLAY=:1 gforth ./tinywm.fs &
DISPLAY=:1 [APP_NAME] &
```

## Usage

- Focus follows pointer.
- Alt+Button1, drag: interactive window move.
- Alt+Button3, drag: interactive window resize.
- Alt+1: raise focused window.

## License

This repository is licensed under the [MIT License](https://github.com/thechampagne/tinywm/blob/main/LICENSE).
