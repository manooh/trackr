---
theme: default
title: Trackr - Deployment Status Tracker
info: |
  Praesentation fuer das Trackr Interview-Projekt.
class: text-left
drawings:
  persist: false
transition: slide-left
mdc: true
---

# Trackr

Deployment Status Tracker als kleine .NET 8 REST API

<div class="mt-8 text-xl opacity-80">
Vorstellung, Architekturentscheidungen und Live-Demo
</div>

<!--
Ziel: ruhig und klar starten.
Ein Satz dazu: Ich wollte aus der Minimalaufgabe ein kleines, realistisches API-Beispiel machen, das man gut lokal starten, verstehen und erweitern kann.
-->

---

# Aufgabe

- Web-Service mit C# / .NET 8
- Endpunkte zum Anzeigen, Anlegen und Loeschen eines Eintrags
- Einfache Datenhaltung
- Docker build- und startbar
- Dokumentation und kurzes README
- Saubere Struktur und grundlegendes DevOps-Verstaendnis

<!--
Quelle: Aufgabenstellung.
Wichtig: Ich erfuelle die Minimalanforderung und zeige bewusst ein bisschen mehr, aber ohne daraus ein grosses System zu machen.
-->

---

# Idee

Ein Deployment Status Tracker fuer Services und Environments.

- passt gut zu CI/CD und DevOps
- bleibt fachlich klein genug fuer eine Interview-Aufgabe
- erlaubt sinnvolle API-Funktionen: Filtern, letzter Stand, Statuswechsel
- kann spaeter realistisch erweitert werden

<!--
Warum nicht Todo-Liste:
Deployment-Status ist naeher an DevOps, Docker, Pipeline und Produktionsdenken.
-->

---

# Vorgehen

- Erstes Grundgeruest mit Codex erstellt und analysiert
- .NET-Projektstruktur, Syntax und Konventionen verstanden
- Neues Projekt von Grund auf aufgebaut
- Funktionalitaet schrittweise ergaenzt
- Tests, Docker, Swagger und README spaeter bewusst nachgezogen

<!--
Wichtig formulieren: AI war ein Werkzeug zum Lernen, Vergleichen und Beschleunigen.
Ich habe den Code nicht nur generieren lassen, sondern nachvollzogen, neu aufgebaut und Entscheidungen getroffen.
-->

---

# Architektur

```text
src/Trackr.Api
  Controllers
  Models
  Repositories
  appsettings.json

tests/Trackr.Api.Tests
```

- Controller fuer HTTP-Verhalten
- Models fuer Request/Response-Strukturen
- Repository-Interface als Speicherabstraktion
- In-Memory Implementierung mit Seed-Daten
- Integrationstests und Repository-Tests

<!--
Backup notes: ./notes.md
Falls jemand nach Details fragt: dort sind Program.cs, Controller, Repository, Tests und Docker-Kommandos.
-->

---

# API

| Methode | Pfad | Zweck |
| --- | --- | --- |
| `GET` | `/api/deployments` | Deployments anzeigen und filtern |
| `GET` | `/api/deployments/{id}` | Einzelnes Deployment anzeigen |
| `GET` | `/api/deployments/latest` | Neuestes Deployment anzeigen |
| `POST` | `/api/deployments` | Deployment anlegen |
| `PUT` | `/api/deployments/{id}/status` | Status aktualisieren |
| `DELETE` | `/api/deployments/{id}` | Deployment loeschen |
| `GET` | `/health` | Health Check |

<!--
Minimalanforderung waere Anzeigen, Anlegen, Loeschen.
Status-Update und latest sind kleine, fachlich passende Erweiterungen.
-->

---

# Wichtige Entscheidungen

- .NET 8 und ASP.NET Core Web API
- In-Memory Repository fuer einfachen lokalen Start
- `IDeploymentRepository` fuer spaetere Austauschbarkeit
- Swagger/OpenAPI fuer Exploration und Demo
- JSON Enums als Strings fuer lesbare Requests
- Tests fokussiert auf Verhalten statt auf jedes Implementierungsdetail

<!--
Falls gefragt: SQLite waere mein naechster Persistenzschritt, aber fuer die Aufgabe war In-Memory bewusst ausreichend.
-->

---

# Demo-Plan

1. Tests ausfuehren
2. API mit Docker Compose starten
3. Swagger UI oeffnen
4. Deployment anlegen
5. Liste und Filter zeigen
6. Status aktualisieren
7. Deployment loeschen
8. Health Check zeigen

<!--
Kommandos:
dotnet test trackr.sln
docker compose up --build
http://localhost:5000/swagger
http://localhost:5000/health
-->

---

# Tests

- Repository-Tests pruefen Kernlogik
- API-Integrationstests pruefen Routing, Validierung, JSON, DI und Controller-Verhalten
- Ziel: genug Sicherheit fuer Refactoring, ohne die kleine Aufgabe zu ueberfrachten

```bash
dotnet test trackr.sln
```

<!--
Beispiele:
- AddAsync trimmt Werte, setzt ID und DeployedAt
- GetAllAsync filtert nach Environment, ServiceName und Status
- Returned deployments sind Kopien
- POST gibt 201 Created und Location zurueck
- Invalid request gibt 400
-->

---

# Docker

```bash
docker compose up --build
```

- Multi-stage Dockerfile
- SDK Image fuer Build
- ASP.NET Runtime Image fuer Ausfuehrung
- App laeuft im Container auf Port `8080`
- Host-Port ist `5000`

```text
http://localhost:5000/swagger
```

<!--
Falls gefragt:
docker compose down
docker build -t trackr-api .
docker run --rm -p 5000:8080 -e ASPNETCORE_ENVIRONMENT=Development trackr-api
-->

---

# Dokumentation

- README mit Build-, Run-, Docker- und Testanleitung
- Swagger UI als interaktive API-Dokumentation
- XML-Kommentare werden in OpenAPI eingebunden
- Beispiel-Requests mit `curl`

<!--
Hier kurz README zeigen, dann Swagger.
-->

---

# Naechste Schritte

- Persistenz mit SQLite oder PostgreSQL
- Authentifizierung und Autorisierung
- Pagination, Sorting und API-Versionierung
- Strukturierte Fehlerantworten mit ProblemDetails
- Observability: Logs, Metriken, Tracing
- CI/CD Pipeline fuer Build, Tests und Docker Image
- Secrets und Konfiguration produktionsnah behandeln
- Container weiter haerten

<!--
Nicht alles waere sofort noetig.
Die Reihenfolge waere fuer mich: Persistenz, Auth, Pagination, Observability, CI/CD.
-->

---

# Fazit

Trackr ist bewusst klein gehalten:

- lokal schnell startbar
- in Docker lauffaehig
- ueber Swagger gut demonstrierbar
- getestet an den wichtigsten Stellen
- fachlich einfach, aber realistisch erweiterbar

<!--
Schlusssatz:
Mir war wichtig, die Aufgabe nicht nur technisch abzuhaken, sondern Entscheidungen zu treffen, die ich im Gespraech begruenden kann.
-->
