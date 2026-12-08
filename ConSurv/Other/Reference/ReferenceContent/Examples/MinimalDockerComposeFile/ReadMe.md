# Minimal docker-compose-file

## Start

Run `task BaseExampleStart` (or shorter: `task beu`) from the repository-base-folder.

Optionally you can create a `Variables.env` in this folder to add some configuration-values.

Example-content for a valid `Variables.env`-file:

```bash
InitialAdminPassword=Adm1npa55w0rd
InitialDatabaseType=PostgreSQL
InitialDatabaseConnectionString="Host=consurv_database;Port=5432;Username=user;Password=pa55w0rd;Database=ConSurvDatabase;IncludeErrorDetail=true;"
```

## Worker

`consurv_worker` is a worker-container (see `ConSurvBackend/Other/Reference/ReferenceContent/Articles/HorizontalScalingConcepts.md`).
It is required for the main-container `consurv` to be healthy, because the main-container does not process cameras itself.
More workers can be added by copying the service (`consurv_worker2`, ...) with a different published port.
In a real setup every worker is reachable via https by the client, for example `worker1.myservice.example.com`.

## Access

### Database

connectionstring: `postgresql://user:pa55w0rd@consurv_database:5432/ConSurvDatabase`

Data for adminer:

System: `PostgreSQL`

Server: `consurv_database`

Username: `user`

Password: `pa55w0rd`

Database: `ConSurvDatabase`
