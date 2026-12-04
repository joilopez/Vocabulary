# Dev Container — contributors

This Dev Container is for **contributors working on this repository** (installer code, Coder template, CI config). It provides a pre-authenticated Docker environment connected to the internal Sopra Steria registry, isolated from the host machine.

It is not the AI.Backbone workspace delivered to end users — that is handled by the installer (`installation/`) or the Coder template (`coder-template/`).

---

## What's inside

| Layer | Details |
|---|---|
| Base image | `registry-innersource.soprasteria.com/ssg-ia/ai.backbone/ongoing_experimentations/backbone-ai-extension/devcontainer:0.3.4-ghe` |
| Docker access | `docker-outside-of-docker` feature — mounts the host Docker socket; includes BuildX and Compose v2 |
| Editor | VS Code with the **Sopra Steria Light** theme applied by default |
| Remote user | `vscode` (uid 1000) |

---

## Prerequisites

| Requirement | Notes |
|---|---|
| Docker Desktop (or equivalent) | Must be running on the host |
| VS Code + Dev Containers extension | `ms-vscode-remote.remote-containers` |
| GitLab Personal Access Token | Needs `read_registry` scope on `registry-innersource.soprasteria.com` |
| Corporate VPN or network access | Required to pull the base image from the internal registry |

---

## Setup

1. Copy `.devcontainer/.env.example` to `.devcontainer/.env` (or create it) and fill in your token:

   ```
   GITLAB_TOKEN=<your-pat>
   ```

2. Open the repository in VS Code and choose **Reopen in Container** when prompted.

   VS Code runs `auth-check.sh` before the container is created (`initializeCommand`). The script reads `.env`, validates the token against the registry, and exits non-zero (blocking container start) if authentication fails.

3. Once inside the container, the `.env` file is deleted automatically (`onCreateCommand`) so credentials do not persist in the container filesystem.

4. Docker is authenticated to the internal registry on every container start (`postStartCommand`) using the `GITLAB_TOKEN` and `GITLAB_USER` environment variables injected at startup.

---

## Auth flow summary

```
VS Code detects devcontainer.json
  └─ initializeCommand: auth-check.sh --env-file .env
       ├─ sources .env  →  exports GITLAB_TOKEN, GITLAB_USER
       └─ validates registry access  →  exits 1 on failure (blocks start)
Container created  →  onCreateCommand: rm -f .devcontainer/.env
Container started  →  postStartCommand: docker login registry-innersource.soprasteria.com
```

---

## Ports

No ports are forwarded by default (`"forwardPorts": []`). Add entries to `devcontainer.json` if you need to expose a local service during development.
