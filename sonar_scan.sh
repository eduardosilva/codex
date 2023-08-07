#!/bin/bash

# Set the SonarQube server URL and token
SONAR_HOST_URL="http://localhost:9000"
SONAR_TOKEN="sqp_796176d977c3962cb9998a545461dfd5de2915cc"

# Run SonarScanner begin command
dotnet sonarscanner begin /k:"codex" /d:sonar.host.url="$SONAR_HOST_URL" /d:sonar.login="$SONAR_TOKEN"

# Build the project
dotnet build

# Run SonarScanner end command
dotnet sonarscanner end /d:sonar.login="$SONAR_TOKEN"
