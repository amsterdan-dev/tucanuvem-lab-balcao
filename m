#!/usr/bin/env bash
# Balcão · m
set -euo pipefail
cd "$(dirname "$0")"
cmd=${1:?Informe o comando}
shift
work=(--rm --user "$(id -u):$(id -g)" -v "$PWD:/workspace" -w /workspace)
sdk=mcr.microsoft.com/dotnet/sdk:10.0.405
case "$cmd" in
  up)
    if [[ -f scripts/setup-local.sh ]]; then exec bash scripts/setup-local.sh "$@"; fi
    exec docker compose up --build -d "$@" ;;
  down) exec docker compose down "$@" ;;
  curl) exec docker run "${work[@]}" --network host "$sdk" curl "$@" ;;
# Balcão · comando
  dotnet|shell)
    mkdir -p .local/nuget
    tty=(-i)
    if [[ -t 0 && -t 1 ]]; then tty+=(-t); fi
    if [[ $cmd == shell ]]; then cmd=bash; fi
    exec docker run "${work[@]}" "${tty[@]}" -e HOME=/tmp -e DOTNET_CLI_HOME=/tmp \
      -e NUGET_PACKAGES=/workspace/.local/nuget "$sdk" "$cmd" "$@" ;;
  *) echo "Comando desconhecido: $cmd" >&2; exit 2 ;;
esac
