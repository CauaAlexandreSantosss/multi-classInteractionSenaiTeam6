#!/usr/bin/env bash
# Uso: ./iniciar-git.sh https://github.com/SEU_USUARIO/SENAIFlix.git
set -e
git init -b main
git add .
git commit -m "chore: estrutura inicial do monorepo SENAIFlix"
git remote add origin "$1"
git push -u origin main
git checkout -b develop
git push -u origin develop
echo "Pronto. Proteja a branch main em Settings > Branches."
