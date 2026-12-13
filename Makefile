ifneq (,$(wildcard .env))
include .env
export
endif

.PHONY: ps psql app-up app-down app-clean

ps:
	@docker compose ps

psql:
	@docker compose exec sneakers_postgres psql -U $(POSTGRES_USER) -d $(POSTGRES_DB)

app-up:
	@docker compose up -d

app-down:
	@docker compose down

app-clean:
	@docker compose down -v
