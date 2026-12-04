#!/usr/bin/env bash
# =============================================================================
# gitlab-auth.sh
# GitLab credentials management via KeePassXC (Linux, WSL, Windows)
# and the native Keychain (macOS)
# Compatible: macOS (Keychain), Linux/WSL/Windows (KeePassXC)
# Runs on the HOST (e.g. as a devcontainer initializeCommand), not inside the
# container — the apt-based KeePassXC install below therefore targets the host.
# Usage: source ./auth-check.sh                       (interactive mode)
#        bash   ./auth-check.sh --env-file <path>      (generates a .env for devcontainer)
#
# Optional environment variables:
#   KEEPASS_DB_PATH    — path to the KeePass database (default: ~/.keepass/gitlab-credentials.kdbx)
#   KEEPASS_PASSWORD   — master password (avoids the interactive prompt); when it
#                        does not unlock the database the script falls back to
#                        prompting instead of failing
# =============================================================================


# Save the caller's shell options so we can restore them however we leave.
# This protects an interactive shell when the script is sourced: a change to
# these options (or a failure under them) must never leak into — or close —
# the parent shell.
_AUTH_CHECK_OLDOPTS=$(set +o)
_auth_check_cleanup() {
  local _rc=$?
  trap - RETURN EXIT
  if [[ -n "${_AUTH_CHECK_OLDOPTS:-}" ]]; then
    eval "$_AUTH_CHECK_OLDOPTS"
    unset _AUTH_CHECK_OLDOPTS
  fi
  return "$_rc"
}
# RETURN fires when the script finishes while sourced; EXIT when run directly.
trap _auth_check_cleanup RETURN EXIT

# Intentionally NO `errexit` (-e): when sourced, an errexit-triggered failure
# would exit — and thus close — the user's interactive shell. Every failure
# path below is handled explicitly instead. `nounset` and `pipefail` stay on.
set -uo pipefail

# --- Configuration -----------------------------------------------------------
GITLAB_URL="https://innersource.soprasteria.com"
KEYCHAIN_SERVICE="gitlab-innersource"
MAX_ATTEMPTS=3

# --- KeePassXC Configuration ------------------------------------------------
# Path to the KeePass database (customizable via env variable)
KEEPASS_DB_PATH="${KEEPASS_DB_PATH:-$HOME/.keepass/gitlab-credentials.kdbx}"
# Internal variable for the master password (session only)
# Can be pre-defined via: export KEEPASS_PASSWORD="my_password"
_KEEPASS_PW=""
# Scratch slot used by _prompt_password to hand a password back to its caller
_PW_RESULT=""

# --- Colors ------------------------------------------------------------------
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

log_info()    { echo -e "${BLUE}ℹ️  $*${NC}"; }
log_success() { echo -e "${GREEN}✅ $*${NC}"; }
log_warn()    { echo -e "${YELLOW}⚠️  $*${NC}"; }
log_error()   { echo -e "${RED}❌ $*${NC}"; }

# --- OS detection ------------------------------------------------------------
detect_os() {
  case "$(uname -s)" in
    Darwin)  echo "macos" ;;
    Linux)
      if grep -qi microsoft /proc/version 2>/dev/null; then
        echo "wsl"
      else
        echo "linux"
      fi
      ;;
    MINGW*|MSYS*|CYGWIN*) echo "windows" ;;
    *)
      log_error "Unsupported OS: $(uname -s)"
      return 1
      ;;
  esac
}

# --- KeePassXC: resolve the CLI binary ---------------------------------------
_keepassxc_cli() {
  local os="$1"
  case "$os" in
    windows)
      if command -v keepassxc-cli &>/dev/null; then
        echo "keepassxc-cli"
      elif [[ -f "/c/Program Files/KeePassXC/keepassxc-cli.exe" ]]; then
        echo "/c/Program Files/KeePassXC/keepassxc-cli.exe"
      else
        echo ""
      fi
      ;;
    *)
      if command -v keepassxc-cli &>/dev/null; then
        echo "keepassxc-cli"
      else
        echo ""
      fi
      ;;
  esac
}

# --- KeePassXC: check / install ----------------------------------------------
ensure_keepassxc() {
  local os="$1"
  local cli
  cli=$(_keepassxc_cli "$os")

  if [[ -n "$cli" ]]; then
    log_success "keepassxc-cli found: $cli"
    return 0
  fi

  case "$os" in
    linux|wsl)
      log_warn "keepassxc-cli not found — installing via apt..."
      if ! (sudo apt update -qq && sudo apt install -y -qq keepassxc); then
        log_error "Failed to install keepassxc"
        return 1
      fi
      if ! command -v keepassxc-cli &>/dev/null; then
        log_error "keepassxc-cli not found after installation"
        return 1
      fi
      log_success "keepassxc installed successfully"
      ;;
    windows)
      log_error "keepassxc-cli not found"
      log_error "Make sure KeePassXC is installed and that keepassxc-cli is in the PATH"
      return 1
      ;;
  esac
}

# --- KeePassXC: check a master password against the database -----------------
# Returns 0 when the password actually opens the database, 1 otherwise.
_keepass_password_valid() {
  local os="$1"
  local pw="$2"
  local cli
  cli=$(_keepassxc_cli "$os")

  [[ -z "$cli" ]] && return 1
  [[ -f "$KEEPASS_DB_PATH" ]] || return 1

  # `ls` is the cheapest read-only command that requires a successful unlock.
  printf '%s\n' "$pw" | "$cli" ls -q "$KEEPASS_DB_PATH" &>/dev/null
}

# --- Password prompt with retries --------------------------------------------
# Shared by "unlock the database" and "create the database": both must re-ask
# instead of aborting the run on a typo or a stray Enter.
#   $1     — prompt label
#   $2     — message logged when the validator rejects the input
#   $3...  — validator, invoked as `<validator...> <password>`; returns 0 to accept
# The accepted password lands in _PW_RESULT (callers clear it once consumed);
# empty input is always rejected and costs one attempt.
_prompt_password() {
  local label="$1"
  local reject_msg="$2"
  shift 2

  _PW_RESULT=""

  if [[ ! -t 0 ]]; then
    log_error "No interactive terminal available — cannot read: ${label}"
    return 1
  fi

  local attempt=0
  local pw=""
  while [[ $attempt -lt $MAX_ATTEMPTS ]]; do
    attempt=$((attempt + 1))
    pw=""
    read -rsp "  🔐 ${label}: " pw || true
    echo >&2

    if [[ -z "$pw" ]]; then
      log_error "The password cannot be empty (attempt ${attempt}/${MAX_ATTEMPTS})"
      continue
    fi

    if "$@" "$pw"; then
      _PW_RESULT="$pw"
      return 0
    fi

    log_error "${reject_msg} (attempt ${attempt}/${MAX_ATTEMPTS})"
  done

  return 1
}

# Validator for a brand-new password: accepts when the confirmation matches.
_confirm_password() {
  local pw="$1"
  local confirm=""
  read -rsp "  🔐 Confirm the password: " confirm || true
  echo >&2
  [[ "$pw" == "$confirm" ]]
}

# --- KeePassXC: obtain and verify the master password ------------------------
# Sets _KEEPASS_PW on success. The password is verified against the database
# BEFORE any entry is read: an empty or wrong master password is re-prompted
# (up to MAX_ATTEMPTS) instead of being silently mistaken for "nothing stored",
# which used to send the user off to re-enter their GitLab PAT.
unlock_keepass_db() {
  local os="$1"

  # A pre-set KEEPASS_PASSWORD is tried first; if it is wrong we fall back to
  # prompting rather than aborting.
  if [[ -n "${KEEPASS_PASSWORD:-}" ]]; then
    if _keepass_password_valid "$os" "$KEEPASS_PASSWORD"; then
      _KEEPASS_PW="$KEEPASS_PASSWORD"
      return 0
    fi
    log_warn "KEEPASS_PASSWORD does not unlock ${KEEPASS_DB_PATH} — asking interactively"
  fi

  if ! _prompt_password "KeePass master password" "Wrong master password" \
       _keepass_password_valid "$os"; then
    log_error "Unable to unlock the KeePass database after ${MAX_ATTEMPTS} attempts"
    return 1
  fi

  _KEEPASS_PW="$_PW_RESULT"
  _PW_RESULT=""
  log_success "KeePass database unlocked"
}

# --- KeePassXC: create the database if missing -------------------------------
ensure_keepass_db() {
  local os="$1"

  if [[ -f "$KEEPASS_DB_PATH" ]]; then
    log_info "KeePass database found: ${KEEPASS_DB_PATH}"
    return 0
  fi

  log_warn "KeePass database not found: ${KEEPASS_DB_PATH}"
  log_info "Creating a new KeePass database..."

  local db_dir
  db_dir=$(dirname "$KEEPASS_DB_PATH")
  mkdir -p "$db_dir"

  local new_pw=""

  if [[ -n "${KEEPASS_PASSWORD:-}" ]]; then
    new_pw="$KEEPASS_PASSWORD"
  else
    if ! _prompt_password "Master password for the new KeePass database" \
         "Passwords do not match" _confirm_password; then
      log_error "No valid master password provided after ${MAX_ATTEMPTS} attempts"
      return 1
    fi
    new_pw="$_PW_RESULT"
    _PW_RESULT=""
  fi

  local cli
  cli=$(_keepassxc_cli "$os")

  printf '%s\n%s\n' "${new_pw}" "${new_pw}" | "$cli" db-create -p "$KEEPASS_DB_PATH" 2>/dev/null || {
    log_error "Failed to create the KeePass database"
    return 1
  }

  _KEEPASS_PW="$new_pw"
  log_success "KeePass database created: ${KEEPASS_DB_PATH}"
}

# --- Read from the keychain --------------------------------------------------
keychain_get() {
  local key="$1"  # "username" or "token"
  local os="$2"

  case "$os" in
    macos)
      security find-generic-password \
        -a "${key}" \
        -s "${KEYCHAIN_SERVICE}" \
        -w 2>/dev/null || true
      ;;

    linux|wsl|windows)
      local cli
      cli=$(_keepassxc_cli "$os")
      if [[ -z "$cli" ]]; then
        echo ""
        return
      fi
      local entry="${KEYCHAIN_SERVICE}-${key}"
      local result
      result=$(echo "${_KEEPASS_PW}" | "$cli" show -q -s "$KEEPASS_DB_PATH" "$entry" -a Password 2>/dev/null) || true
      echo "$result"
      ;;
  esac
}

# --- Write to the keychain ---------------------------------------------------
keychain_set() {
  local key="$1"
  local value="$2"
  local os="$3"

  case "$os" in
    macos)
      # Delete the old entry if it exists, then recreate it
      security delete-generic-password \
        -a "${key}" \
        -s "${KEYCHAIN_SERVICE}" 2>/dev/null || true

      security add-generic-password \
        -a "${key}" \
        -s "${KEYCHAIN_SERVICE}" \
        -w "${value}" \
        -U || log_warn "Unable to store '${key}' in the macOS Keychain"
      ;;

    linux|wsl|windows)
      local cli
      cli=$(_keepassxc_cli "$os")
      if [[ -z "$cli" ]]; then
        log_warn "keepassxc-cli not available — credentials not persisted"
        return
      fi
      local entry="${KEYCHAIN_SERVICE}-${key}"
      # Edit an existing entry, otherwise create it — `edit` and `add` take the
      # same arguments and read the same two lines (db password, then value).
      local action="add"
      if echo "${_KEEPASS_PW}" | "$cli" show -q -s "$KEEPASS_DB_PATH" "$entry" &>/dev/null; then
        action="edit"
      fi
      printf '%s\n%s\n' "${_KEEPASS_PW}" "${value}" | "$cli" "$action" -q "$KEEPASS_DB_PATH" "$entry" -p 2>/dev/null || {
        log_warn "Unable to write KeePass entry '${entry}' (${action})"
      }
      ;;
  esac
}

# --- Validate the token against GitLab ---------------------------------------
validate_gitlab_credentials() {
  local user="$1"
  local token="$2"

  log_info "Validating credentials on ${GITLAB_URL} ..."

  local http_code=""
  local response_body=""
  # Pass the token through a curl config file read from stdin so it never
  # appears in the host process list (ps). The HTTP code is appended after the
  # body via a unique marker, then split off with bash parameter expansion
  # (robust even when the body is empty — unlike grep, which fails on no match).
  response_body=$(printf 'header = "PRIVATE-TOKEN: %s"\n' "$token" \
    | curl -s \
        --max-time 30 \
        --config - \
        --write-out "\n__HTTP_CODE__%{http_code}" \
        "${GITLAB_URL}/api/v4/user" 2>/dev/null) || {
      log_error "Unable to reach ${GITLAB_URL} (timeout or network)"
      return 2
    }
  http_code="${response_body##*__HTTP_CODE__}"
  response_body="${response_body%$'\n'__HTTP_CODE__*}"

  case "$http_code" in
    200)
      # Check that the username matches if jq is available
      if command -v jq &>/dev/null; then
        local returned_user=""
        returned_user=$(echo "$response_body" | jq -r '.username // empty')
        if [[ -n "$returned_user" && "$returned_user" != "$user" ]]; then
          log_warn "Entered username (${user}) ≠ GitLab username (${returned_user})"
          log_warn "The token is valid but belongs to another account"
        fi
      fi
      return 0
      ;;
    401) return 1 ;;
    403) log_error "Access denied (HTTP 403) — check the token scopes" ; return 1 ;;
    *)   log_error "Unexpected response from the server (HTTP ${http_code})" ; return 2 ;;
  esac
}

# --- Interactive credential input --------------------------------------------
# Emits the username on the first line and the token on the second, so a value
# containing spaces is preserved (unlike a space-joined single line).
prompt_credentials() {
  if [[ ! -t 0 ]]; then
    log_error "No interactive terminal available for credential entry"
    return 1
  fi

  local input_user=""
  local input_token=""
  read -rp "  👤 GitLab username: " input_user || true
  # Mask the token input
  read -rsp "  🔑 Personal Access Token (PAT): " input_token || true
  echo >&2
  if [[ -z "$input_user" || -z "$input_token" ]]; then
    log_error "Username and token are required"
    return 1
  fi
  printf '%s\n%s\n' "$input_user" "$input_token"
}

# =============================================================================
# MAIN
# =============================================================================
main() {
  local os=""
  os=$(detect_os) || return 1
  log_info "Detected OS: ${os}"

  # --- KeePassXC initialization (Linux, WSL, Windows) ----------------------
  if [[ "$os" != "macos" ]]; then
    ensure_keepassxc "$os" || return 1
    ensure_keepass_db "$os" || return 1

    # Retrieve + verify the master password (if not already set by
    # ensure_keepass_db, which knows the one it just created).
    if [[ -z "${_KEEPASS_PW}" ]]; then
      unlock_keepass_db "$os" || return 1
    fi
  fi

  local attempt=0
  local gitlab_user=""
  local gitlab_token=""

  while [[ $attempt -lt $MAX_ATTEMPTS ]]; do
    attempt=$((attempt + 1))

    # --- Step 1: Retrieve from the keychain ----------------------------------
    if [[ $attempt -eq 1 ]]; then
      log_info "Attempting to retrieve from the OS keychain ..."

      gitlab_user=$(keychain_get "username" "$os")
      gitlab_token=$(keychain_get "token" "$os")

      if [[ -n "$gitlab_user" && -n "$gitlab_token" ]]; then
        log_success "Credentials found in the keychain (user: ${gitlab_user})"
      else
        log_warn "No credentials found in the keychain"
        gitlab_user=""
        gitlab_token=""
      fi
    fi

    # --- Step 2: Prompt if missing or after a failure ------------------------
    if [[ -z "$gitlab_user" || -z "$gitlab_token" ]]; then
      [[ $attempt -gt 1 ]] && log_warn "Attempt ${attempt}/${MAX_ATTEMPTS}"

      local creds=""
      echo ""
      log_info "Enter your GitLab credentials (${GITLAB_URL})"
      echo ""
      if ! creds=$(prompt_credentials); then
        continue
      fi
      echo ""
      # First line = username, second line = token.
      { IFS= read -r gitlab_user; IFS= read -r gitlab_token; } <<< "$creds"
    fi

    # --- Step 3: Validation --------------------------------------------------
    local validation_status=0
    validate_gitlab_credentials "$gitlab_user" "$gitlab_token" || validation_status=$?

    case $validation_status in
      0)
        log_success "Authentication successful (user: ${gitlab_user})"

        # --- Step 4: Save to the keychain ------------------------------------
        log_info "Saving to the OS keychain ..."
        keychain_set "username" "$gitlab_user" "$os"
        keychain_set "token"    "$gitlab_token" "$os"
        log_success "Credentials saved to the keychain"

        # --- Step 5: Export the environment variables ------------------------
        export GITLAB_USER="$gitlab_user"
        export GITLAB_TOKEN="$gitlab_token"
        log_success "Exported variables: GITLAB_USER, GITLAB_TOKEN"
        echo ""
        log_info "Usage in the current shell:"
        echo "    export GITLAB_USER=\"\$GITLAB_USER\""
        echo "    export GITLAB_TOKEN=\"\$GITLAB_TOKEN\""
        return 0
        ;;

      1)
        log_error "Invalid credentials or expired token"
        # Reset to force re-entry
        gitlab_user=""
        gitlab_token=""
        ;;

      2)
        log_error "Network error — unable to validate the credentials"
        log_warn "Check your network connectivity and the URL: ${GITLAB_URL}"
        # Reset to force re-entry
        gitlab_user=""
        gitlab_token=""
        ;;
    esac
  done

  log_error "Maximum number of attempts reached (${MAX_ATTEMPTS})"
  return 1
}

# --- Generate a secure .env file ---------------------------------------------
# Usage: generate_env_file "/path/to/.env"
# Generates a .env file with GITLAB_USER and GITLAB_TOKEN, permissions 600
generate_env_file() {
  local env_path="$1"
  local env_dir
  env_dir=$(dirname "$env_path")
  mkdir -p "$env_dir"

  # Create the file empty with restrictive permissions BEFORE writing secrets,
  # so the token is never briefly world-readable (chmod-after leaves a window).
  ( umask 077; : > "$env_path" )
  cat > "$env_path" <<EOF
GITLAB_USER=${GITLAB_USER}
GITLAB_TOKEN=${GITLAB_TOKEN}
EOF

  # Re-assert permissions (silently ignored on Windows/NTFS)
  chmod 600 "$env_path" 2>/dev/null || true
  log_success ".env file generated: ${env_path}"
}

# --- Docker login to a GitLab registry ---------------------------------------
docker_registry_login() {
  local registry="${1:-registry-innersource.soprasteria.com}"

  if ! command -v docker &>/dev/null; then
    log_warn "docker not available — skipping login"
    return 0
  fi

  # docker login is idempotent; just (re)authenticate.
  log_info "Logging in to registry ${registry} ..."
  echo "${GITLAB_TOKEN}" | docker login --username "${GITLAB_USER}" --password-stdin "${registry}" 2>/dev/null || {
    log_warn "Docker login to ${registry} failed"
    return 1
  }
  log_success "Logged in to registry ${registry}"
}

# Execution
# --env-file mode: generates a .env and runs docker login (for initializeCommand)
if [[ "${1:-}" == "--env-file" ]]; then
  _env_path="${2:-.devcontainer/.env}"
  _registry="${3:-registry-innersource.soprasteria.com}"

  main
  _auth_rc=$?
  if [[ $_auth_rc -eq 0 ]]; then
    generate_env_file "$_env_path"
    docker_registry_login "$_registry" || true
  fi

  unset _env_path _registry
  # Shell options are restored by the RETURN/EXIT trap (_auth_check_cleanup).
  # `return` works when sourced; the `|| exit` runs only when executed directly.
  # shellcheck disable=SC2317
  return "$_auth_rc" 2>/dev/null || exit "$_auth_rc"
fi

# Standard interactive mode (source ./auth-check.sh)
if [[ "${BASH_SOURCE[0]}" == "${0}" ]]; then
  log_warn "This script must be sourced to export the variables into your shell:"
  echo ""
  echo "    source ${0}"
  echo ""
  log_warn "Running in subprocess mode — the variables will NOT be available in the parent shell."
fi

main "$@"
_auth_rc=$?

# Shell options are restored by the RETURN/EXIT trap (_auth_check_cleanup).
# `return` works when sourced; the `|| exit` runs only when executed directly.
# shellcheck disable=SC2317
return "$_auth_rc" 2>/dev/null || exit "$_auth_rc"
