
#!/usr/bin/env bash

set -e

# IrisEngine Git Updater

GREEN='\033[0;32m'
CYAN='\033[0;36m'
RED='\033[0;31m'
RESET='\033[0m'

echo -e "${CYAN}"
echo "=========================="
echo "     IRIS GIT UPDATER"
echo "=========================="
echo -e "${RESET}"

# Find repository
if ! git rev-parse --is-inside-work-tree >/dev/null 2>&1; then
    echo -e "${RED}Error: Not inside a Git repository.${RESET}"
    exit 1
fi

cd "$(git rev-parse --show-toplevel)"

CURRENT_BRANCH=$(git branch --show-current)

if [ -z "$CURRENT_BRANCH" ]; then
    echo "Error: You're in detached HEAD state."
    exit 1
fi

if ! git remote get-url origin >/dev/null 2>&1; then
    echo "Error: No remote named origin."
    exit 1
fi

echo "Current branch: $CURRENT_BRANCH"
echo
echo "Where should your changes go?"
echo
echo "  1) main"
echo "  2) nightly"
echo
read -r -p "Select destination [1/2]: " choice

case "$choice" in
    1) TARGET="main" ;;
    2) TARGET="nightly" ;;
    *)
        echo "Invalid selection."
        exit 1
        ;;
esac

echo
echo -e "${CYAN}Preparing changes for $TARGET...${RESET}"

# Stage changes
git add -A

# Check for changes
if ! git diff --cached --quiet; then
    echo
    echo "Changes to commit:"
    git diff --cached --stat
    echo

    read -r -p "Commit message: " MESSAGE

    if [ -z "$MESSAGE" ]; then
        echo "Empty commit message. Cancelled."
        exit 1
    fi

    git commit -m "$MESSAGE"
else
    echo "No new changes to commit."
fi

# Fetch remote branches
git fetch origin

# Switch to target branch if necessary
if [ "$CURRENT_BRANCH" != "$TARGET" ]; then

    if git show-ref --verify --quiet "refs/heads/$TARGET"; then
        git switch "$TARGET"
    elif git show-ref --verify --quiet "refs/remotes/origin/$TARGET"; then
        git switch -c "$TARGET" --track "origin/$TARGET"
    else
        echo "Creating new branch: $TARGET"
        git switch -c "$TARGET"
    fi

    # Update target branch if it already exists remotely
    if git show-ref --verify --quiet "refs/remotes/origin/$TARGET"; then
        git pull --ff-only origin "$TARGET"
    fi

    # Merge source branch into destination
    if [ "$CURRENT_BRANCH" != "$TARGET" ]; then
        git merge "$CURRENT_BRANCH" --no-edit
    fi
fi

# Push
echo
echo -e "${CYAN}Pushing to origin/$TARGET...${RESET}"

git push -u origin "$TARGET"

echo
echo -e "${GREEN}=========================="
echo "      SUCCESS!"
echo "==========================${RESET}"
echo "Pushed to: $TARGET"
echo "Current branch: $(git branch --show-current)"
echo
