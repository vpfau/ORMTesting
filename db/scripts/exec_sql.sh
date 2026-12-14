#!/bin/bash

docker exec -i orms-mssql /opt/mssql-tools18/bin/sqlcmd -C -b -S localhost \
  -U "$DB_APP_USER" -P "$DB_APP_PASSWORD" -d "$DB_NAME" \
  -W -s"|" \
  -Q "$1"
