# Mapa de engenharia do Balcão (amostra 01–03)

| Etapa | Estado de partida | Regra ou garantia | Mudança | Prova | Defeito controlado | Recuperação | Marco | Origem da evidência |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 01–02 | Commit inicial vazio na `main` | Processo HTTP responde `/health/live`, build bloqueado pelo lockfile e runtime sem SDK | Fundação da API, Dockerfiles, Compose, `./m`, `.gitignore`, templates, ruleset e CI | `compose config`, `dotnet restore --locked-mode`, `dotnet build -c Release`, `GET /health/live` = 200, `GET /api/catalog` = 404, `POST /health/live` = 405 | Divergência lockfile (`NU1004`, cap. 02) | Reverter por PR ou voltar à tag `balcao-ed1-cap-02` | `balcao-ed1-cap-02` | Simulação local em Docker (proteção remota não verificada) |
