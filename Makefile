ifneq (,$(wildcard .env))
include .env
export
endif

.PHONY: ps psql redis app-up app-down app-clean db-migrate db-update db-seed

ps:
	@docker compose ps

psql:
	@docker compose exec postgres psql -U $(POSTGRES_USER) -d $(POSTGRES_DB)

redis:
	@docker compose exec -it redis redis-cli

app-build:
	@docker compose build

app-up:
	@docker compose up -d

app-down:
	@docker compose down

app-clean:
	@docker compose down -v

db-migrate:
	@dotnet-ef migrations add $(name) -p src/Infrastructure/Persistence -s src/Presentation/WebApi

db-update:
	@dotnet-ef database update -p src/Infrastructure/Persistence -s src/Presentation/WebApi

db-seed:
	@docker compose exec -T postgres psql -U $(POSTGRES_USER) -d $(POSTGRES_DB) < docker/postgres/scripts/seed.sql
